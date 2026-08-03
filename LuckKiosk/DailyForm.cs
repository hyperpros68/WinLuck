
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using IronPdf;
using System.Threading;
using ceTe.DynamicPDF.Printing;
using DispLuck.Info;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using System.Collections.Generic;
using LuckKiosk.dialog;

namespace LuckKiosk 
{
	public partial class DailyForm : Form {
		private Font fontS;
		private Paragraph lineSeparator;

		public DailyForm() {
			InitializeComponent();
			this.FormBorderStyle = FormBorderStyle.None;//윈도우테두리제거방법

			//한글 폰트를 읽어온다.
			BaseFont bf = BaseFont.CreateFont(@"C:\Windows\Fonts\malgun.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
			//Font font = new Font(bf, 12, Font.BOLD | Font.UNDERLINE, CMYKColor.BLACK);
			fontS = new Font(bf, 14.0f);
			fontS.SetStyle(1);
			fontS.SetColor(0, 0, 0);

			lineSeparator = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.0F, 100.0F, CMYKColor.BLACK, Element.ALIGN_LEFT, 1)));
			// Set gap between line paragraphs.
			lineSeparator.SetLeading(0.5F, 0.5F);
		}

		private void DailyForm_Load(object sender, EventArgs e) {
			//lv_daily_list.TileSize = new System.Drawing.Size(320, 15);

			// Title이 「更」으로 시작하는 것
			//var results = GlobalHelpers.mDB.Find(x => x.date.StartsWith("更"));

			/*
			foreach(PointInfo point in GlobalHelpers.mDB.FindAll()) {
				ListViewItem item = new ListViewItem($"{point.pc_num} {point.date} {point.amt_1} {point.bigo}");
				lv_daily_list.Items.Add(item);
			}
			*/
			cb_PcNum.Items.Add("전체");
			for (int i = 0; i < Global.mSetInfo.childNum; i++) {
				cb_PcNum.Items.Add(string.Format($"{i + 1:D3}"));
			}
			cb_PcNum.SelectedIndex = 0;
		}

		private void	bt_close_Click(object sender, EventArgs e) {
			Close();
		}

		private void	bt_clear_Click(object sender, EventArgs e) {
			// admin_pass를 5289$#@!
			DialogOneInput dialogOneInput = new DialogOneInput();
			dialogOneInput.title = "암호를 입력해 주세요";
			dialogOneInput.key = "암호";
			dialogOneInput.passchar = '*';

			dialogOneInput.ShowDialog();
			Debug.WriteLine(dialogOneInput.value);

			Debug.WriteLine(Properties.Settings.Default.agent_pass);
			if (!dialogOneInput.okFlag)		return;

			if (Properties.Settings.Default.agent_pass.Equals(dialogOneInput.value)) {
				// 삭제를 한다.
				if (MessageBox.Show("전체 내역을 삭제 합니다.", "YesOrNo", MessageBoxButtons.YesNo) == DialogResult.Yes) {
					GlobalHelpers.mDB.DeleteMany("1=1");
					MessageBox.Show("전체 삭제 완료.");
					cb_PcNum_SelectedIndexChanged(cb_PcNum, null);
				}	
			} else {
				MessageBox.Show("비밀번호가 틀립니다.");
			}
			return;
		}

		private void print_Click(object sender, EventArgs e) {

			string filename = "Timer_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".pdf";

			// 파일 IO 스트림을 취득한다.
			using (var stream = new FileStream(filename, FileMode.Create, FileAccess.Write)) {
				// Pdf형식의 document를 생성한다.
				Document doc = new Document(PageSize.A4.Rotate(), 10, 10, 10, 10);

				PdfWriter writer = PdfWriter.GetInstance(doc, stream);
				doc.Open();
				try {
					// Create a Simple table
					PdfPTable table = new PdfPTable(8);
					table.SetTotalWidth(new float[] { 10f, 10f, 30f, 11f, 8f, 8f, 8f, 5f });
					table.WidthPercentage = 100;

					PdfPCell cell = new PdfPCell(new Phrase("고정식 영상속도측정기 해상일지[검사]", fontS));
					cell.Border = Rectangle.NO_BORDER;
					cell.Colspan = 8;
					cell.FixedHeight = 36;
					cell.HorizontalAlignment = Element.ALIGN_CENTER;
					table.AddCell(cell);

					string title = string.Format("단속기간 : {0} 부터 {1} 까지", DateTime.Now, DateTime.Now);
					cell = new PdfPCell(new Phrase(title, fontS));
					cell.Border = Rectangle.NO_BORDER;
					cell.Colspan = 5;
					cell.FixedHeight = 20;
					cell.HorizontalAlignment = Element.ALIGN_LEFT;
					table.AddCell(cell);
					title = string.Format("작성일자 : {0}, 처리건수 : {1}건", DateTime.Now, 3);
					cell = new PdfPCell(new Phrase(title, fontS));
					cell.Border = Rectangle.NO_BORDER;
					cell.Colspan = 3;
					cell.FixedHeight = 20;
					cell.HorizontalAlignment = Element.ALIGN_RIGHT;
					table.AddCell(cell);

					table.DefaultCell.HorizontalAlignment = Element.ALIGN_LEFT;

					table.AddCell(new Phrase("일련번호", fontS));
					table.AddCell(new Phrase("위반일자", fontS));
					table.AddCell(new Phrase("위반장소", fontS));
					table.AddCell(new Phrase("위반차량", fontS));
					table.AddCell(new Phrase("주행속도", fontS));
					table.AddCell(new Phrase("제한속도", fontS));
					table.AddCell(new Phrase("초과속도", fontS));
					table.AddCell(new Phrase("위반내용", fontS));

					/*
					foreach (var notice in notices) {

					}
					*/

					// Set First row as header
					//table.He.HeaderRows(1);
					// Add header details
					table.AddCell("Name");
					table.AddCell("Class");
					table.AddCell("Subjects");
					table.AddCell("Result");

					// Add the data
					table.AddCell("Student1");
					table.AddCell("5th");

					table.AddCell("Fail");

					doc.Add(table);
				} catch (Exception ex) {
					Console.WriteLine(ex.Message);
				} finally {
					doc.Close();
					//PrintJob printJob = new PrintJob("Printer Name", filename);
					//printJob.Print();

					// document Close
					PrintDialog printDlg = new PrintDialog();
					PrintDocument printDoc = new PrintDocument();
					//printDoc.DocumentName = "Timer_20240824_135104.pdf";
					printDlg.Document = printDoc;
					printDlg.AllowSelection = true;
					printDlg.AllowSomePages = true;
					//Call ShowDialog  
					if (printDlg.ShowDialog() == DialogResult.OK) {
						//printDlg.PrinterSettings.PrinterName.
						PrintJob printJob = new PrintJob(printDlg.PrinterSettings.PrinterName, filename);
						printJob.Print();

						//printDoc.Print();
					}
				}

			}
		}

		// 날자별 합계
		// 정산 지우기는 관리자만 할수 있게...
		private void cb_PcNum_SelectedIndexChanged(object sender, EventArgs e) {
			//var groupedPost = GlobalHelpers.mDB.Find(p => p.amt_1 > 10).GroupBy(p.* Group Condition *);
			//var groupedPost = GlobalHelpers.mDB.Find(p => p.amt_1 > 10).GroupBy(p => p.pc_num);
			//var groupedPost = GlobalHelpers.mDB.FindAll().Gr.GroupBy(p=> p.pc_num);
			string pc_num = ((ComboBox)sender).Text;
			IEnumerable<PointInfo> result = null;
			if (!"전체".Equals(pc_num)) {
				result = GlobalHelpers.mDB.Query()
							.Where(p => p.pc_num.Equals(pc_num))
							.OrderBy(p => p.date)
							//.GroupBy()
							.ToList();
			} else {
				result = GlobalHelpers.mDB.Query()
							.OrderBy(p => p.date)
							//.GroupBy()
							.ToList();
			}
			int	sum	= 0;
			lv_daily_list.Items.Clear();
			foreach (PointInfo point in result) {
				ListViewItem item = new ListViewItem($"{point.pc_num, 3} {point.date} {point.amt_1, 10:n0} {point.bigo, 10}");
				lv_daily_list.Items.Add(item);
				sum += point.amt_1;
			}

			lb_total_sum.Text = string.Format($"{{0:N0}}", sum);
		}
	}
}
