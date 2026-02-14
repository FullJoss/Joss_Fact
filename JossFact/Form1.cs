using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using JossFact.generatePDF;
using System.Linq;

namespace JossFact
{
    public partial class Form1 : Form
    {
        private int totalAmount;
        private NumerFacture nFact;
        public Form1()
        {
            InitializeComponent();
            initInput();
            totalAmount = 0;
            nFact = new NumerFacture(); 
        }

        void initInput()
        {
            // informations
            nifBox.Text = "6011848391";
            statBox.Text = "61906 11 2022 0 05043";
            mailBox.Text = "cyberfastamboditsiry@gmail.com";
            telBox.Text = "0346845838 / 0341404755";
            // Facture
            clientBox.Text = "Josie Harilanto";
            AdressBox.Text = "Amboditsiry";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            CalculateFacture(sender, e);

            string[] blocInfo = new string[] { nifBox.Text, statBox.Text, mailBox.Text, dateBox.Text, telBox.Text, clientBox.Text, AdressBox.Text, txtTel.Text, nFact.Num.ToString().PadLeft(5, '0') };

            nFact.Increment();

            string outfile = "facture.pdf";
            //Creation du document
            PDFCyber doc = new PDFCyber(gridProduct, labelArret, labelTotal, blocInfo);
            PdfWriter.GetInstance(doc.GetDoc(), new FileStream(outfile, FileMode.Create));

            doc.WriteInTheDoc();

            Process.Start(@"cmd.exe ", @"/c " + outfile);
        }

        private void CalculateFacture(object sender, EventArgs e)
        {
            // Completer\Corriger le formulaire
            try
            {
                totalAmount = 0;
                for (int i = 0; i < gridProduct.RowCount - 1; i++)
                {

                    if (gridProduct["PU", i].Value.ToString() == "") gridProduct["PU", i].Value = "00";
                    if (gridProduct["QTE", i].Value.ToString() == "") gridProduct["QTE", i].Value = "01";

                    int qte = Convert.ToInt32(gridProduct["QTE", i].Value.ToString());
                    int pu = Convert.ToInt32(gridProduct["PU", i].Value.ToString());
                    gridProduct["MONTANT", i].Value = pu * qte;
                    totalAmount += pu * qte;
                }

                labelTotal.Text = $"{totalAmount} Ar";
                labelArret.Text = $"{Alphabet.NumberToAlphabet(totalAmount)}ariary";

            } catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }

        private void supCell_Click(object sender, EventArgs e)
        {
            if (gridProduct.SelectedCells.Count <= 0) return;
            if (gridProduct.RowCount <= 1) return;
            if (gridProduct.SelectedCells[0].RowIndex == gridProduct.RowCount - 1) return;

            gridProduct.Rows.RemoveAt(gridProduct.SelectedCells[0].RowIndex);
        }
    }
}
