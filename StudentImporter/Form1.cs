using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace StudentImporter
{
    public partial class Form1 : Form
    {
        private readonly List<string> _emails = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private Student Validate(StudentDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Element boşdur");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("E-poçt boşdur");

            int age;
            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException("Yaş ədəd deyil: " + dto.Age);

            if (age < 16 || age > 60)
                throw new InvalidAgeException("Yaş 16–60 aralığında olmalıdır: " + age);

            string email = dto.Email.Trim();
            if (_emails.Contains(email))
                throw new DuplicateEmailException(email);

            _emails.Add(email);

            return new Student
            {
                Name = dto.Name,
                Age = age,
                Email = email
            };
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";
            lstErrors.Items.Clear();
            _emails.Clear();
            dgvStudents.DataSource = null;

            List<Student> students = new List<Student>();

            try
            {
                string path = Path.Combine(Application.StartupPath, "students.json");
                string json = File.ReadAllText(path);

                List<StudentDto> items =
                    JsonConvert.DeserializeObject<List<StudentDto>>(json);

                if (items == null)
                    throw new JsonSerializationException("JSON siyahısı boşdur (null).");

                for (int i = 0; i < items.Count; i++)
                {
                    try
                    {
                        students.Add(Validate(items[i]));
                    }
                    catch (InvalidAgeException ex)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                }

                dgvStudents.DataSource = students;
                lblStatus.Text = "Hazırdır: " + students.Count + " düzgün, " +
                    lstErrors.Items.Count + " xətalı element";
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("students.json faylı tapılmadı.", "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            catch (JsonException ex)
            {
                MessageBox.Show("JSON faylı düzgün deyil: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            catch (IOException ex)
            {
                MessageBox.Show("Fayl oxunarkən xəta baş verdi: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Xəta";
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }
    }
}
