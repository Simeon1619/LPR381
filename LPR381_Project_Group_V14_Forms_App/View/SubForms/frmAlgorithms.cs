using LPR381_Project;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LPR381_Project_Group_V14_Forms_App.View.SubForms
{
    public partial class frmAlgorithms : Form
    {
        private LinearProgrammingModel model;
        private double[,] initialtableau;
        private double[,] finalTable;
        private string filePath;

        public frmAlgorithms()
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

        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (model == null)
            {
                MessageBox.Show("Please load an input file first.");
                return;
            }

            if (cmbAlgorithm.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an algorithm to use.");
                return;
            }

            string algorithm = cmbAlgorithm.SelectedItem.ToString();
            string result = string.Empty;
            initialtableau = SolverAlgorithms.InitializeTableau(model);
            // Define a dictionary mapping algorithm names to Func<object> (or appropriate return type)
            var algorithmMap = new Dictionary<string, Func<object>>
            {
                ["Primal Simplex"] = () =>
                {
                    if (model.IsMaximization)
                        return SolverAlgorithms.PrimalSimplex(initialtableau);
                    else
                        return "Primal Simplex only works for LP's with '>=' constraints.";
                },
                ["Dual Simplex"] = () => SolverAlgorithms.PerformDualSimplex(),
                ["Branch & Bound"] = () => SolverAlgorithms.BranchAndBound(),
                ["Cutting Plane"] = () => SolverAlgorithms.CuttingPlane(),
                ["Knapsack - Branch & Bound"] = () => SolverAlgorithms.Knapsack(model)
            };
            if (algorithmMap.TryGetValue(algorithm, out var func))
            {
                result = (string)func();
                rtbOutput.Text = result;
                // Use result as needed

            }
            else
            {
                MessageBox.Show("Please select a valid algorithm.");
                return;
            }
        }
    }
}
