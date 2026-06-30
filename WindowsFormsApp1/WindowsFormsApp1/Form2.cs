using System;
using System.IO;
using System.Collections.Generic; // เพิ่มตัวนี้เข้ามาเพื่อใช้งาน List
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        // เปลี่ยนชื่อไฟล์ใหม่ เพื่อไม่ให้ตีกับข้อมูลแบบเก่าที่เราเคยเซฟไว้
        private string fileName = "all_sales_history.txt";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // 1. สร้างหัวข้อคอลัมน์ของตาราง
            if (dataGridView1 != null)
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("Menu", "รายการอาหาร");
                dataGridView1.Columns.Add("Price", "ราคา/จาน");
                dataGridView1.Columns.Add("Qty", "จำนวน");
                dataGridView1.Columns.Add("Total", "รวม (บาท)");
            }

            // 2. โหลดประวัติ "ยอดทั้งหมด" กลับมาแสดงบนตาราง
            if (File.Exists(fileName))
            {
                try
                {
                    string[] savedData = File.ReadAllLines(fileName);
                    foreach (string line in savedData)
                    {
                        // แยกข้อความด้วยเครื่องหมายลูกน้ำ แล้วเอาไปใส่ในแต่ละช่องของตาราง
                        string[] data = line.Split(',');
                        if (data.Length == 4)
                        {
                            dataGridView1.Rows.Add(data[0], data[1], data[2], data[3]);
                        }
                    }
                }
                catch { }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // ดึงข้อมูลจำนวนจาน
            int greenCurryQty = int.TryParse(textBox1.Text, out int gc) ? gc : 0;
            int tomYumQty = int.TryParse(textBox2.Text, out int ty) ? ty : 0;
            int padThaiQty = int.TryParse(textBox3.Text, out int pt) ? pt : 0;

            int totalResult = (greenCurryQty * 50) + (tomYumQty * 80) + (padThaiQty * 60);

            // ป้องกันกรณีกดปุ่มเล่นๆ โดยไม่ได้สั่งอะไร
            if (totalResult == 0)
            {
                MessageBox.Show("กรุณากรอกจำนวนอาหารก่อนคิดเงินครับ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. เตรียมข้อมูลเพื่อนำไป โชว์ในตาราง + เซฟลงไฟล์
            List<string> linesToSave = new List<string>();

            if (greenCurryQty > 0)
            {
                dataGridView1.Rows.Add("แกงเขียวหวานไก่", 50, greenCurryQty, greenCurryQty * 50);
                linesToSave.Add($"แกงเขียวหวานไก่,50,{greenCurryQty},{greenCurryQty * 50}");
            }
            if (tomYumQty > 0)
            {
                dataGridView1.Rows.Add("ต้มยำกุ้ง", 80, tomYumQty, tomYumQty * 80);
                linesToSave.Add($"ต้มยำกุ้ง,80,{tomYumQty},{tomYumQty * 80}");
            }
            if (padThaiQty > 0)
            {
                dataGridView1.Rows.Add("ผัดไทย", 60, padThaiQty, padThaiQty * 60);
                linesToSave.Add($"ผัดไทย,60,{padThaiQty},{padThaiQty * 60}");
            }

            // ขีดเส้นแบ่งบิลแต่ละรอบ
            dataGridView1.Rows.Add("--- บิลใหม่ ---", "", "", $"รวม: {totalResult}");
            linesToSave.Add($"--- บิลใหม่ ---,,,{totalResult}");

            // 4. บันทึก "ต่อท้าย" ลงไฟล์ประวัติ
            try
            {
                File.AppendAllLines(fileName, linesToSave);
            }
            catch { }

            // 5. ล้างช่องตัวเลขให้เป็นช่องว่าง เพื่อรอรับลูกค้าคนต่อไป
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";

            MessageBox.Show($"ยอดของบิลนี้คือ {totalResult:#,##0} บาท\n(บันทึกลงประวัติเรียบร้อยแล้ว)", "คิดเงินสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}