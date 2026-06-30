using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // เมื่อผู้ใช้คลิกปุ่ม "เข้าสู่ระบบ"
        private void button1_Click(object sender, EventArgs e)
        {
            // [แก้ไขจุดที่ 1] กำหนดรหัสผ่านที่ถูกต้อง (ไม่ปล่อยว่าง)
            string usernameCorrect = "admin";
            string passwordCorrect = "1234";

            // 1. ตรวจสอบก่อนว่าผู้ใช้ลืมกรอกข้อมูลช่องใดช่องหนึ่งหรือไม่
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบทั้งช่องชื่อผู้ใช้และรหัสผ่าน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ตรวจสอบค่าที่พิมพ์ใน textBox1 และ textBox2 ว่าถูกต้องหรือไม่
            if (textBox1.Text == usernameCorrect && textBox2.Text == passwordCorrect)
            {
                textBox1.BackColor = Color.LightGreen;
                textBox2.BackColor = Color.LightGreen;

                MessageBox.Show("ยินดีต้อนรับเข้าสู่โปรแกรมคิดเลขเร็ว!", "เข้าสู่ระบบสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // [แก้ไขจุดที่ 2] ใส่โค้ดเปิด Form2 และซ่อนหน้าแรก
                Form2 gameForm = new Form2(); // สร้างหน้า Form2 ขึ้นมา
                gameForm.Show();             // สั่งให้หน้า Form2 แสดงหน้าจอ
                this.Hide();                  // ซ่อนหน้าล็อกอิน (Form1) นี้ลงไป
            }
            else
            {
                textBox1.BackColor = Color.MistyRose;
                textBox2.BackColor = Color.MistyRose;

                MessageBox.Show("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง กรุณาลองใหม่อีกครั้ง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            textBox1.BackColor = Color.White;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.BackColor = Color.White;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // ปล่อยว่างไว้
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
