using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentEntryForm
{
    public partial class Form1 : Form
    {
        string filePath = "students.txt";
        public Form1()
        {
            InitializeComponent();
           

        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void StudentInfo_Click(object sender, EventArgs e)
        {
            //string name = txtName.Text;
            //string Age = txtAge.Text;
            //string course = txtCourse.Text;

            //string studentData = name + "," + Age + "," + course;

            //File.AppendAllText(filePath, studentData + Environment.NewLine);

            //lblResult.Text = "✅ Student Saved:\n" +
            //                 "Name: " + name + "\n" +
            //                 "Age: " + Age + "\n" +
            //                 "Course: " + course;
        
            if (txtName.Text == "" || txtAge.Text == "" || txtCourse.Text == "")
            {
                MessageBox.Show("❌ Please fill all details!");
                return;
            }

            string name = txtName.Text;
            string age = txtAge.Text;
            string course = txtCourse.Text;

            string studentData = name + "," + age + "," + course;
            File.AppendAllText(filePath, studentData + Environment.NewLine);

            lblResult.Text = "✅ Student Saved Successfully!";
        }

            
        

        private void Clear_Click(object sender, EventArgs e)
        {
           txtAge.Text= string.Empty;
            txtCourse.Text= string.Empty;
            txtName.Text= string.Empty; 

        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
