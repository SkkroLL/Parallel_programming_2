using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parallel_programming_2
{
    public partial class Form1 : Form
    {
        private int[] originalArray = { 5, 2, 8, 1, 9, 3, 7, 4, 6, 2, 8, 1, 5, 9 };

        public Form1()
        {
            InitializeComponent();
            UpdateOriginalArrayDisplay();
        }

        private void UpdateOriginalArrayDisplay()
        {
            txtOriginal.Text = string.Join(", ", originalArray);
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSearchValue.Text, out int searchValue))
            {
                MessageBox.Show("Введите корректное число для поиска");
                return;
            }

            txtOutput.Clear();
            AppendOutput("Начальный массив: " + string.Join(", ", originalArray));

            // Создаем основную задачу для удаления дубликатов
            Task<int[]> removeDuplicatesTask = Task.Run(() => RemoveDuplicates(originalArray));

            // Continuation task для сортировки
            Task<int[]> sortTask = removeDuplicatesTask.ContinueWith(prevTask =>
            {
                int[] uniqueArray = prevTask.Result;
                AppendOutput("После удаления дубликатов: " + string.Join(", ", uniqueArray));
                return SortArray(uniqueArray);
            });

            // Continuation task для бинарного поиска
            Task<bool> searchTask = sortTask.ContinueWith(prevTask =>
            {
                int[] sortedArray = prevTask.Result;
                AppendOutput("После сортировки: " + string.Join(", ", sortedArray));
                return BinarySearch(sortedArray, searchValue);
            });

            // Задача для отображения результата поиска
            searchTask.ContinueWith(prevTask =>
            {
                bool found = prevTask.Result;
                if (found)
                {
                    AppendOutput($"Число {searchValue} найдено в массиве");
                }
                else
                {
                    AppendOutput($"Число {searchValue} не найдено в массиве");
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());// Выполняем в UI потоке
        }

        private int[] RemoveDuplicates(int[] array)
        {
            Task.Delay(500).Wait(); 
            HashSet<int> uniqueSet = new HashSet<int>(array);
            return new List<int>(uniqueSet).ToArray();
        }

        private int[] SortArray(int[] array)
        {
            Task.Delay(500).Wait(); 
            Array.Sort(array);
            return array;
        }

        private bool BinarySearch(int[] array, int value)
        {
            Task.Delay(500).Wait(); 
            return Array.BinarySearch(array, value) >= 0;
        }

        private void AppendOutput(string text)
        {
            if (txtOutput.InvokeRequired)
            {
                txtOutput.Invoke(new Action(() =>
                {
                    txtOutput.AppendText(text + Environment.NewLine);
                }));
            }
            else
            {
                txtOutput.AppendText(text + Environment.NewLine);
            }
        }

        private void btnGenerateNew_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            originalArray = new int[15];
            for (int i = 0; i < originalArray.Length; i++)
            {
                originalArray[i] = rand.Next(1, 20);
            }
            UpdateOriginalArrayDisplay();
            txtOutput.Clear();
        }
    }
}
