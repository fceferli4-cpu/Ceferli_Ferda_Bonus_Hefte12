using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace TelebeIdxalcisi
{
    public partial class Form1 : Form
    {
        private const int MinAge = 16;
        private const int MaxAge = 60;

        private readonly List<string> _emails = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";
            lstErrors.Items.Clear();
            dgvStudents.DataSource = null;
            _emails.Clear();
            var students = new List<Student>();

            try
            {
                string path = Path.Combine(Application.StartupPath, "students.json");
                string json;
                using (var reader = new StreamReader(path, Encoding.UTF8))
                {
                    json = reader.ReadToEnd();
                }

                List<StudentDto> items =
                    JsonConvert.DeserializeObject<List<StudentDto>>(json);

                // Boş fayl və ya "null" yazılıbsa
                if (items == null)
                {
                    MessageBox.Show("students.json faylı boşdur.", "Xəbərdarlıq",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblStatus.Text = "Fayl boşdur";
                    return;
                }

                for (int i = 0; i < items.Count; i++)
                {
                    // Hər element ayrıca yoxlanılır ki, biri səhv olanda digərləri davam etsin
                    try
                    {
                        students.Add(Validate(items[i]));
                    }
                    catch (InvalidAgeException ex)
                    {
                        AddError(i + 1, ex.Message);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        AddError(i + 1, ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        AddError(i + 1, ex.Message);
                    }
                }

                dgvStudents.DataSource = students;
                lblStatus.Text = "Hazırdır: " + students.Count + " düzgün, "
                    + lstErrors.Items.Count + " xətalı element";

                SaveErrorLog();
            }
            catch (FileNotFoundException)
            {
                ShowError("students.json faylı tapılmadı.");
            }
            catch (JsonException ex)
            {
                ShowError("JSON faylı düzgün deyil: " + ex.Message);
            }
            catch (IOException ex)
            {
                ShowError("Fayl oxunarkən xəta baş verdi: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError("Fayla giriş icazəsi yoxdur: " + ex.Message);
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }

        // Bir elementi yoxlayır və Student-ə çevirir
        private Student Validate(StudentDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Element boşdur");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("E-poçt boşdur");

            int age;
            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException("Yaş ədəd deyil: " + dto.Age);

            if (age < MinAge || age > MaxAge)
                throw new InvalidAgeException("Yaş 16–60 aralığında olmalıdır: " + age);

            string email = dto.Email.Trim();
            if (_emails.Contains(email, StringComparer.OrdinalIgnoreCase))
                throw new DuplicateEmailException(email);

            _emails.Add(email);
            return new Student { Name = dto.Name, Age = age, Email = email };
        }

        private void AddError(int number, string message)
        {
            lstErrors.Items.Add("Element " + number + ": " + message);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblStatus.Text = "Xəta";
        }

        // Əlavə tapşırıq: xətaları tarixlə errors.log faylına yazır
        private void SaveErrorLog()
        {
            if (lstErrors.Items.Count == 0)
                return;

            try
            {
                string path = Path.Combine(Application.StartupPath, "errors.log");
                using (var writer = new StreamWriter(path, true, Encoding.UTF8))
                {
                    foreach (object item in lstErrors.Items)
                    {
                        writer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + item);
                    }
                }
            }
            catch (IOException ex)
            {
                ShowLogWarning(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowLogWarning(ex.Message);
            }
        }

        private void ShowLogWarning(string message)
        {
            MessageBox.Show("errors.log yazıla bilmədi: " + message, "Xəbərdarlıq",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
