using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using FinancialCrm.Models;
namespace FinancialCrm
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        FinancialCrmDbEntities db = new FinancialCrmDbEntities();
        int count = 0;
        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            var totalBalance = db.Banks.Sum(x => x.BankBalance);
            lblTotalBalance.Text = totalBalance.ToString() + " ₺";

            var lastBankProcessAmount = db.BankProcesses.OrderByDescending(x=>x.BankProcessId).Take(1).Select(y=>y.Amount).FirstOrDefault();
            lblLastBankProcessAmount.Text = lastBankProcessAmount.ToString() + " ₺";

            //Chart 1 Kodları
            var bankData = db.Banks.Select(x => new
            {
                x.BankTitle,
                x.BankBalance

            }).ToList();
            chart1.Series.Clear();
            var series = chart1.Series.Add("Series1");
            foreach(var item in bankData) 
            {
                series.Points.AddXY(item.BankTitle, item.BankBalance);
            
            
            }

            //Chart 2 Kodları
            var billData = db.Bills.Select(x => new
            {
                x.BillTitle,
                x.BillAmount
            }).ToList();

            chart2.Series.Clear();
            chart2.Legends.Clear();

            var series2 = chart2.Series.Add("Faturalar");
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

            // 🔹 Dilim üstünde SADECE fiyat
            series2.IsValueShownAsLabel = true;
            series2.Label = "#VALY ₺";

            // 🔹 Legend sağda olsun ve fatura adı yazsın
            chart2.Legends.Add(new System.Windows.Forms.DataVisualization.Charting.Legend());
            chart2.Legends[0].Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Right;
            chart2.Legends[0].Alignment = StringAlignment.Near;

            chart2.ChartAreas[0].Position.Auto = false;
            chart2.ChartAreas[0].Position.X = 0;
            chart2.ChartAreas[0].Position.Y = 100;
            chart2.ChartAreas[0].Position.Width = 60;   // 🔥 pie alanı
            chart2.ChartAreas[0].Position.Height = 90;

            foreach (var item in billData)
            {
                
                var point = series2.Points.Add((double)item.BillAmount);
                point.LegendText = item.BillTitle;   
            }

            //Chart 3 Kodları
            var spendingData = db.Spendings.GroupBy(x => x.SpendingTitle).Select(y => new
            {
                Title = y.Key,
                TotalAmount = y.Sum(x => x.SpendingAmaount),
            }).ToList();
            chart3.Series.Clear();
            var series3 = chart3.Series.Add("Harcamalar");
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            

            foreach (var item in spendingData)
            {
                series3.Points.AddXY(item.Title, item.TotalAmount);
            }



           
        }




        private void timer1_Tick_1(object sender, EventArgs e)
        {
            count++;

            if (count % 4 == 1)
            {
                var electricBill = db.Bills
                    .Where(x => x.BillTitle == "Elektrik Faturası")
                    .Select(y => y.BillAmount)
                    .FirstOrDefault();

                lblBillingTitle.Text = "Elektrik Faturası";
                lblBillAmount.Text = electricBill.ToString() + " ₺";
            }

            if (count % 4 == 2)
            {
                var electricBill = db.Bills
                    .Where(x => x.BillTitle == "Doğalgaz Faturası")
                    .Select(y => y.BillAmount)
                    .FirstOrDefault();

                lblBillingTitle.Text = "Doğalgaz Faturası";
                lblBillAmount.Text = electricBill.ToString() + " ₺";
            }

            if (count % 4 == 3)
            {
                var electricBill = db.Bills
                    .Where(x => x.BillTitle == "Su Faturası")
                    .Select(y => y.BillAmount)
                    .FirstOrDefault();

                lblBillingTitle.Text = "Su Faturası";
                lblBillAmount.Text = electricBill.ToString() + " ₺";
            }

            if (count % 4 == 0)
            {
                var electricBill = db.Bills
                    .Where(x => x.BillTitle == "İnternet Faturası")
                    .Select(y => y.BillAmount)
                    .FirstOrDefault();

                lblBillingTitle.Text = "İnternet Faturası";
                lblBillAmount.Text = electricBill.ToString() + " ₺";
            }
        }

      
    }
}
