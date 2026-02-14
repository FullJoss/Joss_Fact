using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace JossFact
{
    internal class NumerFacture
    {
        private int numero;
        private string path = "numeroFacture.txt";


        public NumerFacture() {

            numero = 1;

            initializeFile();

        }
        private void initializeFile()
        {
            try
            {
                if (File.Exists(path))
                {
                    StreamReader sr = new StreamReader(path);
                    numero = Convert.ToInt32(sr.ReadLine());
                    sr.Close();
                }
                else
                {
                    StreamWriter sw = File.CreateText(path);
                    sw.WriteLine(numero);
                    sw.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("\tNumero du facture\n" + ex.Message);
            }
        }

        private void refreshFile()
        {
            try
            { 
                StreamWriter sw = File.CreateText(path);
                    sw.WriteLine(numero);
                    sw.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("\tNumero du facture\n" + ex.Message);
            }
        }

        public int Num { get => numero; set => numero = value; }

        public void Increment()
        {
            numero++;
            refreshFile();
        }
    }
}
