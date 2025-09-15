using LPR381_Project;
using MathNet.Numerics.LinearAlgebra;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LPR381_Project_Group_V14_Forms_App.View.SubForms
{
    public partial class frmSensitivityAnalysis : Form
    {
        private LinearProgrammingModel model;
        private double[,] initialtableau;
        private double[,] finalTable;
        private string filePath;
        public frmSensitivityAnalysis()
        {
            InitializeComponent();
        }
        public void SetLP(bool IsMax, List<double> zCoefficients, List<List<double>> Constraints, List<double> RightHandSides, List<string> ConstraintSigns, List<string> VariableTypes, double[,] initialtableau, double[,] finalTable)
        {
            model = new LinearProgrammingModel();
            model.IsMaximization = IsMax;
            model.ObjectiveCoefficients = zCoefficients;
            model.Constraints = Constraints;
            model.RightHandSides = RightHandSides;
            model.ConstraintSigns = ConstraintSigns;
            model.VariableTypes = VariableTypes;
            this.initialtableau = initialtableau;
            this.finalTable = finalTable;
        }
        public void SetInputFile(string filname)
        {
            filePath = filname;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog file = new SaveFileDialog();
            file.FileName = "Output.txt";
            file.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (file.ShowDialog() == DialogResult.OK)
            {
                var outputPath = file.FileName;
                FileHandler.WriteOutputFile(outputPath, rtbOutput.Text);
            }
        }

        private void frmSensitivityAnalysis_Load(object sender, EventArgs e)
        {
            string result = string.Empty;
            initialtableau = SolverAlgorithms.InitializeTableau(model);
            result = SolverAlgorithms.PrimalSimplex(initialtableau);
            finalTable = SolverAlgorithms.getOptimalTableau();
            SensitivityAnalysis ca = new SensitivityAnalysis(initialtableau, finalTable);
            rtbOutput.Text = "";
            //Cbv
            rtbOutput.AppendText("Cbv = ");
            string caOutput = "[\t";
            for (int i = 0; i < ca.cBV.Length; i++)
            {
                caOutput += $"{Math.Round(ca.cBV[i], 4)}\t";
            }
            caOutput += "]";
            rtbOutput.AppendText(caOutput + "\n");

            //B
            caOutput = "";
            Matrix<double> matrixB = Matrix<double>.Build.DenseOfArray(ca.B).Transpose();
            double[,] bArray = matrixB.ToArray();

            rtbOutput.AppendText("\n B =");
            for (int i = 0; i < bArray.GetLength(0); i++)
            {
                caOutput = "\t[\t";
                for (int j = 0; j < bArray.GetLength(1); j++)
                {
                    caOutput += $"{Math.Round(bArray[i, j], 4)}\t";
                }
                caOutput += "]";
                rtbOutput.AppendText(caOutput + "\n");
            }

            caOutput = "";

            //B-1
            rtbOutput.AppendText($"\n B-1 =");
            double[,] bInverseArray = ca.BInverse.Transpose().ToArray();
            for (int i = 0; i < bInverseArray.GetLength(0); i++)
            {
                caOutput = "\t[\t";
                for (int j = 0; j < bInverseArray.GetLength(1); j++)
                {
                    caOutput += $"{Math.Round(bInverseArray[i, j], 4)}\t";
                }
                caOutput += "]";
                rtbOutput.AppendText(caOutput + "\n");
            }


            rtbOutput.AppendText($"\nCbvB-1 =");
            caOutput = "[\t";
            double[,] cBVbInverse = ca.CbvBinverse.ToArray();
            for (int i = 0; i < cBVbInverse.GetLength(1); i++)
            {
                caOutput += $"{Math.Round(cBVbInverse[0, i], 4)}\t";
            }
            caOutput += "]";
            rtbOutput.AppendText(caOutput + "\n");


            rtbOutput.AppendText($"\nb =");
            caOutput = "";
            for (int i = 0; i < ca.z.Length; i++)
            {
                caOutput += $"\t[\t{Math.Round(ca.z[i], 4)}\t]\n";
            }
            rtbOutput.AppendText(caOutput + "\n");

            //Add elements to comboboxes
            //Changes - Rows
            cmbSenChangesRow.Items.Clear();
            cmbSenChangesRow.Items.Add("Z");
            for (int i = 1; i <= model.Constraints.Count; i++)
            {
                cmbSenChangesRow.Items.Add($"Constraint {i}");
            }

            //Changes - Columns
            List<string> header = SolverAlgorithms.header;
            cmbSenChangesColumn.Items.Clear();
            for (int i = 0; i < header.Count; i++)
            {
                cmbSenChangesColumn.Items.Add(header[i]);
            }

            //Ranges - Rows
            cmbSenRangesRow.Items.Clear();
            cmbSenRangesRow.Items.Add("Z");
            for (int i = 1; i <= model.Constraints.Count; i++)
            {
                cmbSenRangesRow.Items.Add($"Constraint {i}");
            }

            //Ranges - Columns
            //List<string> header = SolverAlgorithms.header;
            cmbSenRangesColumn.Items.Clear();
            for (int i = 0; i < header.Count; i++)
            {
                cmbSenRangesColumn.Items.Add(header[i]);
            }

            //Shadow Prices
            cmbSenShadowPrices.Items.Clear();
            for (int i = 1; i <= model.Constraints.Count; i++)
            {
                cmbSenShadowPrices.Items.Add($"Constraint {i}");
            }
        }

        private void btnAddConstraint_Click(object sender, EventArgs e)
        {
            double[,] addConstraintTableau = new double[finalTable.GetLength(0) + 1, finalTable.GetLength(1) + 1];

            for (int i = 0; i < finalTable.GetLength(0); i++)
            {
                for (int j = 0; j < finalTable.GetLength(1) - 1; j++)
                {
                    addConstraintTableau[i, j] = finalTable[i, j];
                }
                addConstraintTableau[i, finalTable.GetLength(1)] = finalTable[i, finalTable.GetLength(1) - 1];
            }

            string[] constraint = txtSenAddConstraint.Text.Split(' ');
            for (int i = 0; i < constraint.Length - 2; i++)
            {
                addConstraintTableau[finalTable.GetLength(0), i] = double.Parse(constraint[i]);
            }

            addConstraintTableau[finalTable.GetLength(0), finalTable.GetLength(1)] = double.Parse(constraint[constraint.Length - 1]);

            List<string> header = SolverAlgorithms.header;
            header.Add(header[header.Count - 1]);
            if (constraint[constraint.Length - 2] == "<=")
            {
                header[header.Count - 2] = "s" + (model.ObjectiveCoefficients.Count + 1);
                addConstraintTableau[finalTable.GetLength(0), finalTable.GetLength(1) - 1] = 1;
            }
            else if (constraint[constraint.Length - 2] == ">=")
            {
                header[header.Count - 2] = "e" + (model.ObjectiveCoefficients.Count + 1);
                addConstraintTableau[finalTable.GetLength(0), finalTable.GetLength(1) - 1] = -1;
            }
            else
            {
                header[header.Count - 2] = "s" + (model.ObjectiveCoefficients.Count + 1) + "/e" + (model.ObjectiveCoefficients.Count + 1);
            }

            rtbOutput.Text = string.Join("\t", header) + "\n" + SolverAlgorithms.DisplayTableau(addConstraintTableau);
        }

        private void btnSenChanges_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Sensitivity Analysis\nThe value in row " + cmbSenChangesRow.Text + " and column " + cmbSenChangesColumn.Text + " will be changed to " + txtSenChangesValue.Text + "\n");

            double[,] newTableau = initialtableau.Clone() as double[,];
            int row = cmbSenChangesRow.SelectedIndex;
            int column = cmbSenChangesColumn.SelectedIndex;
            if (row == 0)
            {
                newTableau[row, column] = double.Parse(txtSenChangesValue.Text) * -1;
            }
            else
            {
                newTableau[row, column] = double.Parse(txtSenChangesValue.Text);
            }
            sb.AppendLine("New initial tableau:\n" + string.Join("\t", SolverAlgorithms.header) + "\n" + SolverAlgorithms.DisplayTableau(newTableau) + "\n");

            string result = SolverAlgorithms.PrimalSimplex(newTableau);
            double[,] newFinalTable = SolverAlgorithms.getOptimalTableau();
            sb.AppendLine("New final tableau:\n" + string.Join("\t", SolverAlgorithms.header) + "\n" + SolverAlgorithms.DisplayTableau(newFinalTable) + "\n");

            sb.AppendLine(SolverAlgorithms.GetSolution(newFinalTable));
            rtbOutput.Text = sb.ToString();
        }

        private void btnSenRanges_Click(object sender, EventArgs e)
        {
            if (cmbSenRangesRow.SelectedIndex != -1 && cmbSenRangesColumn.SelectedIndex != -1)
            {
                int selectedRow = cmbSenRangesRow.SelectedIndex;
                int selectedCol = cmbSenRangesColumn.SelectedIndex;

                string ProblemType = "";
                if (model.IsMaximization)
                    ProblemType = "max";
                else
                    ProblemType = "min";

                SensitivityAnalysis ca = new SensitivityAnalysis(initialtableau, finalTable);
                string result = ca.CalculateRanges(selectedCol, selectedRow, ProblemType);
                rtbOutput.Text = result;
            }
            else
            {
                MessageBox.Show("Ensure that you have selected a value from both comboboxes.");
            }
        }

        private void btnSenShadowPrices_Click(object sender, EventArgs e)
        {
            int selectedConstraint = cmbSenShadowPrices.SelectedIndex;

            SensitivityAnalysis ca = new SensitivityAnalysis(initialtableau, finalTable);

            rtbOutput.Text = "";
            rtbOutput.AppendText($"\nSHADOW PRICE FOR CONSTRAINT {selectedConstraint + 1}\n");

            rtbOutput.AppendText($"\nCbvB-1 x b =");
            string caOutput = "[\t";
            double[,] cBVbInverse = ca.CbvBinverse.ToArray();
            for (int i = 0; i < cBVbInverse.GetLength(1); i++)
            {
                caOutput += $"{Math.Round(cBVbInverse[0, i], 4)}\t";
            }
            caOutput += "] x";


            for (int i = 0; i < ca.z.Length; i++)
            {
                caOutput += $"\t[\t{Math.Round(ca.z[i], 4)}\t]\n";
                caOutput += new string('\t', cBVbInverse.GetLength(1) + 2);
            }
            Matrix<double> matrixZ = Matrix<double>.Build.DenseOfColumnArrays(ca.z);

            double zOld = ca.CbvBinverse.Multiply(matrixZ).ToArray()[0, 0];

            rtbOutput.AppendText(caOutput + "\n");
            rtbOutput.AppendText($"Zold = {Math.Round(zOld, 3)}\n\n");


            double[] newB = ca.z;

            newB[selectedConstraint] += 1;
            rtbOutput.AppendText($"\nCbvB-1 x b =");
            caOutput = "[\t";
            for (int i = 0; i < cBVbInverse.GetLength(1); i++)
            {
                caOutput += $"{Math.Round(cBVbInverse[0, i], 4)}\t";
            }
            caOutput += "] x";


            for (int i = 0; i < ca.z.Length; i++)
            {
                caOutput += $"\t[\t{Math.Round(ca.z[i], 4)}\t]\n";
                caOutput += new string('\t', cBVbInverse.GetLength(1) + 2);
            }
            Matrix<double> newMatrixZ = Matrix<double>.Build.DenseOfColumnArrays(newB);

            double zNew = ca.CbvBinverse.Multiply(newMatrixZ).ToArray()[0, 0];

            rtbOutput.AppendText(caOutput + "\n");
            rtbOutput.AppendText($"Znew = {Math.Round(zNew, 3)}\n\n");


            rtbOutput.AppendText($"Shadow Price = Znew - Zold = {Math.Round(zNew - zOld, 3)}\n\n");
        }

        private void btnDuality_Click(object sender, EventArgs e)
        {
            rtbOutput.Text = "";

            LinearProgrammingModel dualModel = new LinearProgrammingModel();
            dualModel.IsMaximization = !model.IsMaximization;
            dualModel.ObjectiveCoefficients = model.RightHandSides;

            dualModel.Constraints = new List<List<double>>();
            for (int i = 0; i < model.ObjectiveCoefficients.Count; i++)
            {
                dualModel.Constraints.Add(new List<double>());
                for (int j = 0; j < model.Constraints.Count; j++)
                {
                    dualModel.Constraints[i].Add(model.Constraints[j][i]);
                }
            }

            dualModel.RightHandSides = model.ObjectiveCoefficients;

            dualModel.ConstraintSigns = new List<string>();
            for (int i = 0; i < model.VariableTypes.Count; i++)
            {
                if (model.VariableTypes[i] == "+")
                {
                    dualModel.ConstraintSigns.Add(">=");
                }
                else if (model.VariableTypes[i] == "-")
                {
                    dualModel.ConstraintSigns.Add("<=");
                }
                else
                {
                    dualModel.ConstraintSigns.Add("=");
                }
            }

            dualModel.VariableTypes = new List<string>();
            for (int i = 0; i < model.ConstraintSigns.Count; i++)
            {
                if (model.ConstraintSigns[i] == "+")
                {
                    dualModel.VariableTypes.Add(">=");
                }
                else if (model.ConstraintSigns[i] == "-")
                {
                    dualModel.VariableTypes.Add("<=");
                }
                else
                {
                    dualModel.VariableTypes.Add("=");
                }
            }



            double[,] dualInitialTableau = SolverAlgorithms.InitializeTableau(dualModel);

            for (int i = 0; i < dualModel.ObjectiveCoefficients.Count; i++)
            {
                for (int j = 0; j < dualModel.ConstraintSigns.Count; j++)
                {
                    if (dualModel.ConstraintSigns[j] == ">=")
                    {
                        dualInitialTableau[j + 1, i] = -1 * dualInitialTableau[j + 1, i];
                        dualInitialTableau[j + 1, dualInitialTableau.GetLength(1) - 1] = -1 * dualInitialTableau[j + 1, dualInitialTableau.GetLength(1) - 1];
                    }
                }
            }

            string result = SolverAlgorithms.PerformDualSimplex();
            double[,] dualFinalTable = SolverAlgorithms.getOptimalTableau();
            rtbOutput.Text = result;

            //MessageBox.Show("Primary: " + finalTable[0, finalTable.GetLength(1) - 1] + "\nDual: " + dualFinalTable[0, dualFinalTable.GetLength(1) - 1]);
            if (finalTable[0, finalTable.GetLength(1) - 1] == dualFinalTable[0, dualFinalTable.GetLength(1) - 1])
            {
                rtbOutput.AppendText("The model has a strong duality\n");
            }
            else
            {
                rtbOutput.AppendText("The model has a weak duality\n");
            }
        }
    }
}
