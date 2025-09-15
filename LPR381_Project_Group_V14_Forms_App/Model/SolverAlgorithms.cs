using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LPR381_Project
{
    internal class SolverAlgorithms
    {
        private static LinearProgrammingModel model = new LinearProgrammingModel();
        public static List<string> header = new List<string>();
        private static double[,] latestTableau = null;
        private static double optimalValue = 0;
        private static List<double> optimalVariables = new List<double>();
        private static bool cuttingHeaderFlag = false;

        public static double[,] InitializeTableau(LinearProgrammingModel givenModel)
        {
            model = givenModel;
            int rows = model.Constraints.Count + 1;
            int cols = model.ObjectiveCoefficients.Count + model.Constraints.Count + 1;

            double[,] tableau = new double[rows, cols];

            for (int i = 0; i < model.ObjectiveCoefficients.Count; i++)
                //tableau[0, i] = model.IsMaximization ? -model.ObjectiveCoefficients[i] : model.ObjectiveCoefficients[i];
                tableau[0, i] = -model.ObjectiveCoefficients[i];

            for (int i = 0; i < model.Constraints.Count; i++)
            {
                for (int j = 0; j < model.ObjectiveCoefficients.Count; j++)
                    tableau[i + 1, j] = model.Constraints[i][j];

                tableau[i + 1, model.ObjectiveCoefficients.Count + i] = 1;
                tableau[i + 1, cols - 1] = model.RightHandSides[i];
            }

            latestTableau = tableau;

            return tableau;
        }

        private static string DisplayCanonicalForm()
        {
            var sb = new StringBuilder();

            string maxmin = string.Empty;
            if (model.IsMaximization)
                maxmin = "Maximize Z: ";
            else
                maxmin = "Minimize Z: ";
            string obj = string.Empty;
            //if (model.IsMaximization)
            //{
                obj = "- " + model.ObjectiveCoefficients[0].ToString() + "x1";
                header.Add("x1");
                for (int i = 1; i < model.ObjectiveCoefficients.Count; i++)
                {
                    /*if (model.ObjectiveCoefficients[i] <= 0)
                    {
                        obj = obj + " + " + model.ObjectiveCoefficients[i] + "x" + (i + 1);
                        header.Add("x" + (i + 1));
                    }
                    else
                    {*/
                        obj = obj + " - " + model.ObjectiveCoefficients[i] + "x" + (i + 1);
                        header.Add("x" + (i + 1));
                    //}
                }
            /*}
            else
            {
                obj = model.ObjectiveCoefficients[0].ToString() + "x1";
                header.Add("x1");
                for (int i = 1; i < model.ObjectiveCoefficients.Count; i++)
                {
                    if (model.ObjectiveCoefficients[i] <= 0)
                    {
                        obj = obj + " - " + model.ObjectiveCoefficients[i] + "x" + (i + 1);
                        header.Add("x" + (i + 1));
                    }
                    else
                    {
                        obj = obj + " + " + model.ObjectiveCoefficients[i] + "x" + (i + 1);
                        header.Add("x" + (i + 1));
                    }
                }
            }*/
            string buildLine = maxmin + obj + " = 0";
            sb.AppendLine(buildLine);
            sb.AppendLine("Subject to:");
            for (int i = 0; i < model.Constraints.Count; i++)
            {
                List<double> currentConstraint = model.Constraints[i];
                string constraints = string.Empty;

                /*if (model.IsMaximization == false)
                    constraints = "-";*/

                constraints += currentConstraint[0].ToString() + "x1";

                if (model.IsMaximization)
                {
                    for (int j = 1; j < currentConstraint.Count; j++)
                    {
                        if (currentConstraint[j] >= 0)
                            constraints = constraints + " + " + currentConstraint[j] + "x" + (j + 1);
                        else
                            constraints = constraints + " - " + currentConstraint[j] + "x" + (j + 1);
                    }
                }
                else
                {
                    for (int j = 1; j < currentConstraint.Count; j++)
                    {
                        if (currentConstraint[j] >= 0)
                            constraints = constraints + " - " + currentConstraint[j] + "x" + (j + 1);
                        else
                            constraints = constraints + " + " + currentConstraint[j] + "x" + (j + 1);
                    }
                }


                if (model.ConstraintSigns[i] == "<=")
                {
                    constraints += " + s" + (i + 1);
                    header.Add("s" + (i + 1));
                }
                else if (model.ConstraintSigns[i] == ">=")
                {
                    constraints += " + e" + (i + 1);
                    header.Add("e" + (i + 1));
                }

                //if (model.IsMaximization)
                sb.AppendLine(constraints + " = " + model.RightHandSides[i]);
                //else
                    //sb.AppendLine(constraints + " = -" + model.RightHandSides[i]);
            }

            header.Add("rhs");

            return sb.ToString();
        }

        public static string DisplayTableau(double[,] tableau)
        {
            var sb = new StringBuilder();
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (tableau[i, j] % 1 == 0)
                        sb.Append(tableau[i, j] + "\t");
                    else
                        sb.Append(tableau[i, j].ToString("F3") + "\t");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        private static int GetPivotColumn(double[,] tableau)
        {
            int cols = tableau.GetLength(1);
            for (int j = 0; j < cols - 1; j++)
            {
                if (tableau[0, j] < 0 && model.IsMaximization)
                    return j;
                else if (tableau[0, j] > 0 && !model.IsMaximization)
                    return j;
            }
            return -1;
        }

        private static int GetPivotRow(double[,] tableau, int pivotColumn)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            double minRatio = double.PositiveInfinity;
            int pivotRow = -1;

            for (int i = 1; i < rows; i++)
            {
                if (tableau[i, pivotColumn] > 0)
                {
                    double ratio = tableau[i, cols - 1] / tableau[i, pivotColumn];
                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        pivotRow = i;
                    }
                }
            }

            return pivotRow;
        }

        private static double[,] PerformPivot(double[,] tableau, int pivotRow, int pivotColumn)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            double[,] newTableau = new double[rows, cols];
            //MessageBox.Show("Pivot Row: " + pivotRow + "\nPivot Column: " + pivotColumn);
            double pivotValue = tableau[pivotRow, pivotColumn];

            for (int j = 0; j < cols; j++)
                newTableau[pivotRow, j] = tableau[pivotRow, j] / pivotValue;

            for (int i = 0; i < rows; i++)
            {
                if (i == pivotRow)
                    continue;

                double multiplier = tableau[i, pivotColumn];
                for (int j = 0; j < cols; j++)
                    newTableau[i, j] = tableau[i, j] - multiplier * newTableau[pivotRow, j];
            }

            return newTableau;
        }

        public static string GetSolution(double[,] tableau)
        {
            var sb = new StringBuilder();
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);
            optimalVariables.Clear();

            if (tableau[0, cols - 1] % 1 == 0)
                sb.AppendLine("Objective value: " + tableau[0, cols - 1]);
            else
                sb.AppendLine("Objective value: " + tableau[0, cols - 1].ToString("F3"));

            //sb.AppendLine("Objective value: " + tableau[0, cols - 1]);//(model.IsMaximization ? tableau[0, cols - 1] : -tableau[0, cols - 1]));
            optimalValue = tableau[0, cols - 1];

            int counter = 0;
            for (int j = 0; j < model.ObjectiveCoefficients.Count; j++)
            {
                bool isBasic = true;
                double value = 0;
                double sum = 0;
                counter += 1;

                for (int i = 0; i < rows; i++)
                {
                    if (tableau[i, j] == 1)
                        value = tableau[i, cols - 1];
                    else if (tableau[i, j] != 0)
                        isBasic = false;

                    sum += tableau[i, j];
                }

                if (!IsInteger(sum) || sum.ToString() != "1")
                    isBasic = false;

                if (isBasic)
                {
                    if (value % 1 == 0)
                        sb.AppendLine("x" + (j + 1) + " = " + value);
                    else
                        sb.AppendLine("x" + (j + 1) + " = " + value.ToString("F3"));

                    optimalVariables.Add(value);
                }
                else
                {
                    sb.AppendLine("x" + (j + 1) + " = 0");
                    optimalVariables.Add(0);
                }
            }

            return sb.ToString();
        }

        public static LinearProgrammingModel minProblem(LinearProgrammingModel model)
        {
            for (int i = 0; i < model.ObjectiveCoefficients.Count; i++)
            {
                if (model.ObjectiveCoefficients[i] >= 0)
                model.ObjectiveCoefficients[i] = -model.ObjectiveCoefficients[i];
            }

            return model;
        }

        //********************* Primal Simplex - Begin *********************
        public static string PrimalSimplex(double[,] tableau)
        {
            if (!cuttingHeaderFlag)
                header = new List<string>();
            var sb = new StringBuilder();

            //tableau = latestTableau;//InitializeTableau(model);
            if (model.IsMaximization)
            {
                sb.AppendLine("Canonical Form:");
                sb.AppendLine(DisplayCanonicalForm());
                sb.AppendLine("Initial Tableau:");
                sb.AppendLine(String.Join("\t", header));
                sb.AppendLine(DisplayTableau(tableau));
            }

            int counter = 1;
            while (true)
            {
                counter++;
                var pivotColumn = GetPivotColumn(tableau);
                if (pivotColumn == -1)
                    break;

                var pivotRow = GetPivotRow(tableau, pivotColumn);
                if (pivotRow == -1)
                {
                    MessageBox.Show("Problem is unbounded.");
                    break;
                }

                tableau = PerformPivot(tableau, pivotRow, pivotColumn);
                sb.AppendLine("Tableau " + counter + ":");
                sb.AppendLine(String.Join("\t", header));
                sb.AppendLine(DisplayTableau(tableau));
            }

            latestTableau = tableau;
            sb.AppendLine("Optimal Solution:");
            sb.AppendLine(GetSolution(tableau));

            return sb.ToString();
        }

        public static double[,] getOptimalTableau()
        {
            return latestTableau;
        }

        private static bool IsInteger(double value)
        {
            return Math.Abs(value % 1) < 0.0001;
        }
        //********************* Primal Simplex - End *********************

        //********************* Dual Simplex - Begin *********************
        private static int GetDualPivotRow(double[,] tableau)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            double[] negativeRhs = new double[rows];

            for (int i = 0; i < rows; i++)
            {
                if (tableau[i, cols - 1] < 0)
                    negativeRhs[i] = tableau[i, cols - 1];
                else
                    negativeRhs[i] = 0;
            }

            double minRhs = 0;
            int pivotRow = -1;
            for (int i = 0; i < rows; i++)
            {
                if (negativeRhs[i] < minRhs)
                {
                    minRhs = negativeRhs[i];
                    pivotRow = i;
                }
            }

            return pivotRow;
        }

        private static int GetDualPivotColumn(double[,] tableau, int pivotRow)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            double minRatio = double.PositiveInfinity;
            int pivotColumn = -1;

            for (int i = 0; i < cols - 1; i++)
            {
                if (tableau[pivotRow, i] < 0)
                {
                    double ratio = Math.Abs(tableau[0, i] / tableau[pivotRow, i]);
                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        pivotColumn = i;
                    }
                }
            }

            return pivotColumn;
        }

        public static string DualSimplex(double[,] tableau)
        {
            //double[,] tableau = latestTableau;
            var sb = new StringBuilder();
            int counter = 1;
            bool flag = false;
            while (true)
            {
                counter++;
                var pivotRow = GetDualPivotRow(tableau);
                if (pivotRow == -1)
                    break;

                var pivotColumn = GetDualPivotColumn(tableau, pivotRow);
                if (pivotColumn == -1)
                {
                    //throw new InvalidOperationException("Problem is infeasable.");
                    MessageBox.Show("Problem is infeasable.");
                    sb.AppendLine("Problem is infeasable.");
                    flag = true;
                    break;
                }

                tableau = PerformPivot(tableau, pivotRow, pivotColumn);
                sb.AppendLine("\nTableau " + counter + ":");
                sb.AppendLine(String.Join("\t", header));
                sb.AppendLine(DisplayTableau(tableau));
            }
            latestTableau = tableau;

            if (flag)
            {
                GetSolution(tableau);
                return sb.ToString();
            }

            if (model.IsMaximization)
            {
                sb.AppendLine("Optimal Solution:");
                sb.AppendLine(GetSolution(tableau));
            }
            else
                sb.AppendLine("End of Dual Simplex");

            return sb.ToString();
        }
        //********************* Dual Simplex - End *********************

        //********************* Perform Dual Simplex - Begin *********************
        public static string PerformDualSimplex()
        {
            header = new List<string>();
            var sb = new StringBuilder();
            sb.AppendLine("Canonical Form:\n" + DisplayCanonicalForm());

            sb.AppendLine("Initial Tableau:");
            sb.AppendLine(String.Join("\t", header));
            sb.AppendLine(DisplayTableau(latestTableau));

            sb.AppendLine(DualSimplex(latestTableau));
            sb.AppendLine(PrimalSimplex(latestTableau));

            return sb.ToString();
        }
        //********************* Perform Dual Simplex - End *********************

        //********************* Branch & Bound Simplex - Begin *********************
        public static string BranchAndBound()
        {
            var sb = new StringBuilder();
            sb.AppendLine(PrimalSimplex(latestTableau));

            var tableau = latestTableau;

            int counter = 0;
            int xCounter = 1;
            int nextCounter = 1;
            while (true)
            {
                if (AllIntegerVariables(tableau))
                    break;

                if (AddBranch(tableau) == tableau)
                    break;

                counter++;
                sb.AppendLine("Sub-Problem " + counter + ".1: x" + xCounter + " <= " + nextCounter);
                nextCounter++;
                sb.AppendLine("Sub-Problem " + (counter+1) + ".2: x" + xCounter + " >= " + nextCounter + "\n");
                tableau = AddBranch(tableau);

                sb.AppendLine("Tableau: ");
                header.RemoveAt(header.Count - 1);
                header.Add("s" + (model.ObjectiveCoefficients.Count + counter));
                header.Add("rhs");
                sb.AppendLine(String.Join("\t", header));
                sb.AppendLine(DisplayTableau(tableau));

                sb.AppendLine(DualSimplex(tableau));

                tableau = latestTableau;
                //break;
            }

            return sb.ToString();
        }

        private static string Branch(double[] variable)
        {
            var sb = new StringBuilder();

            knapsackTableau1 = MoveRow(knapsackTableau1, (int)variable[1]);
            knapsackTableau1[forcedVariables.Count, 1] = 0;
            for (int i = 0; i < knapsackTableau1.GetLength(0); i++)
            {
                rank[i] = (int)knapsackTableau1[i, 0];
                //MessageBox.Show(rank[i].ToString());
            }
            knapsackTableau1 = newKnapsack(knapsackTableau1, 1);

            string spHeading = string.Empty;
            if (forcedVariables.Count >= 0)
            {

                for (int i = 0; i <= forcedVariables.Count; i++)
                {
                    if (knapsackTableau1[i, 1] == 1)
                    {
                        spHeading += ".2";
                    }
                    else if (knapsackTableau1[i, 1] == 0)
                    {
                        spHeading += ".1";
                    }
                }
            }

            sb.AppendLine("Sub-Problem " + spHeading + ": x" + variable[0] + " = 0");
            string secondSPHeading = spHeading.Remove(spHeading.Length - 1);
            secondSPHeading += "2";
            sb.AppendLine("Sub-Problem " + secondSPHeading + ": x" + variable[0] + " = 1\n");

            sb.AppendLine("Sub-Problem " + spHeading + knapsackHeader + DisplayTableau(knapsackTableau1));
            if (getSubProblemVariable(knapsackTableau1)[0] == 0)
                sb.AppendLine(getKnapsackSolution(knapsackTableau1) + "\n");
            else
                sb.AppendLine("*****Not Optimal*****\n");

            knapsackTableau2 = knapsackTableau1;
            knapsackTableau2[forcedVariables.Count, 1] = 1;
            knapsackTableau2 = newKnapsack(knapsackTableau2, 1);

            spHeading = string.Empty;
            if (forcedVariables.Count >= 0)
            {

                for (int i = 0; i <= forcedVariables.Count; i++)
                {
                    if (knapsackTableau2[i, 1] == 1)
                    {
                        spHeading += ".2";
                    }
                    else if (knapsackTableau2[i, 1] == 0)
                    {
                        spHeading += ".1";
                    }
                }
            }

            sb.AppendLine("Sub-Problem " + spHeading + knapsackHeader + DisplayTableau(knapsackTableau2));
            if (getSubProblemVariable(knapsackTableau2)[0] == 0)
                sb.AppendLine(getKnapsackSolution(knapsackTableau2) + "\n");
            else
                sb.AppendLine("*****Not Optimal*****\n");

            if (getSubProblemVariable(knapsackTableau1)[0] == 0)
                knapsackTableau1 = knapsackTableau2;
            else if (getSubProblemVariable(knapsackTableau2)[0] == 0)
                knapsackTableau2 = knapsackTableau1;

            //MessageBox.Show(DisplayTableau(knapsackTableau1));

            return sb.ToString();
        }

        private static double[,] AddBranch(double[,] tableau)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            double minFraction = 0.6;
            int cutRow = -1;
            bool flag = false;
            double value = 0;
            double fraction = 0;

            for (int i = 1; i < rows; i++)
            {
                bool isInteger = true;

                if (model.IsMaximization)
                {
                    for (int j = 0; j < model.VariableTypes.Count; j++)
                    {
                        if ((tableau[i, j] == 1) && (model.VariableTypes[j] != "int"))
                        {
                            isInteger = false;
                            break;
                        }
                    }
                }
                else
                {
                    for (int j = 0; j < model.VariableTypes.Count; j++)
                    {
                        if ((tableau[i, j] == 1) && (model.VariableTypes[j] == "int"))
                        {
                            isInteger = false;
                            break;
                        }
                    }
                }



                if (isInteger)
                {
                    value = tableau[i, cols - 1];
                    fraction = value - Math.Floor(value);
                    if (Math.Abs(fraction - 0.5) == minFraction)
                    {
                        flag = true;
                        break;
                    }
                    else if (Math.Abs(fraction - 0.5) < minFraction)
                    {
                        minFraction = fraction;
                        cutRow = i;
                    }
                }
            }

            if (flag)
            {
                for (int i = 1; i < rows; i++)
                {
                    if (tableau[i, 0] == 1)
                    {
                        cutRow = i;
                        break;
                    }
                }
            }

            if (cutRow == -1)
            {
                //throw new InvalidOperationException("No suitable row found for cutting plane.");
                MessageBox.Show("No suitable row found for cutting plane.");
                return tableau;
            }

            var newTableau = new double[rows + 1, cols + 1];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    newTableau[i, j] = tableau[i, j];
                }
            }

            for (int j = 0; j < cols; j++)
            {
                newTableau[rows, j] = Math.Floor(tableau[cutRow, j]) - tableau[cutRow, j];
            }

            for (int j = 0; j < rows + 1; j++)
            {
                newTableau[j, cols] = newTableau[j, cols - 1];
                newTableau[j, cols - 1] = 0;
            }

            newTableau[rows, cols - 1] = 1;

            return newTableau;
        }
        //********************* Branch & Bound Simplex - End *********************

        //********************* Cutting Plane Algorithm - Begin *********************
        public static string CuttingPlane()
        {
            cuttingHeaderFlag = true;
            header = new List<string>();
            var sb = new StringBuilder();

            if (!model.IsMaximization)
            {
                //double[,] initialTableau =
                //InitializeTableau(model);
                sb.Append(DisplayCanonicalForm());
                sb.Append("\nInitial Tableau: \n" + DisplayTableau(latestTableau));
                sb.AppendLine(String.Join("\t", header));
                sb.AppendLine(DualSimplex(latestTableau));
                //MessageBox.Show("Optimal Tableau: \n" + DisplayTableau(optimalDualTableau));
                model = minProblem(model);
            }
            
            /*sb.AppendLine("Canonical Form:");
            sb.AppendLine(DisplayCanonicalForm(model));*/

            sb.AppendLine(PrimalSimplex(latestTableau));

            var tableau = latestTableau;
            /*sb.AppendLine("Initial Tableau:");
            sb.AppendLine(String.Join("\t", header));
            sb.AppendLine(DisplayTableau(tableau));*/

            int counter = 0;
            while (true)
            {
                if (AllIntegerVariables(tableau))
                    break;

                if (AddCuttingPlane(tableau) == tableau)
                    break;

                counter++;
                sb.AppendLine("Cut " + counter + ": \n");
                tableau = AddCuttingPlane(tableau);

                sb.AppendLine("Tableau (with cutting constraint): ");
                header.RemoveAt(header.Count - 1);
                header.Add("s" + (model.ObjectiveCoefficients.Count + counter));
                header.Add("rhs");
                sb.AppendLine(String.Join("\t", header));
                sb.AppendLine(DisplayTableau(tableau));

                sb.AppendLine(DualSimplex(tableau));

                tableau = latestTableau;
                //break;
            }

            /*if (!model.IsMaximization)
            {
                sb.AppendLine("Optimal Solution:");
                sb.AppendLine(GetSolution(tableau));
            }*/
            
            return sb.ToString();
        }

        private static bool AllIntegerVariables(double[,] tableau)
        {
            for (int i = 0; i < optimalVariables.Count; i++)
            {
                if ((!IsInteger(optimalVariables[i])) && (model.VariableTypes[i] == "int"))
                    return false;
            }
            return true;
        }

        private static double[,] AddCuttingPlane(double[,] tableau)
        {
            int rows = tableau.GetLength(0);
            int cols = tableau.GetLength(1);

            double minFraction = 0.6;
            int cutRow = -1;
            bool flag = false;
            double value = 0;
            double fraction = 0;

            for (int i = 1; i < rows; i++)
            {
                bool isInteger = true;

                if (model.IsMaximization)
                {
                    for (int j = 0; j < model.VariableTypes.Count; j++)
                    {
                        if ((tableau[i, j] == 1) && (model.VariableTypes[j] != "int"))
                        {
                            isInteger = false;
                            break;
                        }
                    }
                }
                else
                {
                    for (int j = 0; j < model.VariableTypes.Count; j++)
                    {
                        if ((tableau[i, j] == 1) && (model.VariableTypes[j] == "int"))
                        {
                            isInteger = false;
                            break;
                        }
                    }
                }

                

                if (isInteger)
                {
                    value = tableau[i, cols - 1];
                    fraction = value - Math.Floor(value);
                    if (Math.Abs(fraction - 0.5) == minFraction)
                    {
                        flag = true;
                        break;
                    }
                    else if (Math.Abs(fraction - 0.5) < minFraction)
                    {
                        minFraction = fraction;
                        cutRow = i;
                    }
                }
            }

            if (flag)
            {
                for (int i = 1; i < rows; i++)
                {
                    if (tableau[i, 0] == 1)
                    {
                        cutRow = i;
                        break;
                    }
                }
            }

            if (cutRow == -1)
            {
                //throw new InvalidOperationException("No suitable row found for cutting plane.");
                MessageBox.Show("No suitable row found for cutting plane.");
                return tableau;
            }

            var newTableau = new double[rows + 1, cols+1];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    newTableau[i, j] = tableau[i, j];
                }
            }

            for (int j = 0; j < cols; j++)
            {
                newTableau[rows, j] = Math.Floor(tableau[cutRow, j]) - tableau[cutRow, j];
            }

            for (int j = 0; j < rows+1; j++)
            {
                newTableau[j, cols] = newTableau[j, cols - 1];
                newTableau[j, cols - 1] = 0;
            }

            newTableau[rows, cols - 1] = 1;

            return newTableau;
        }
        //********************* Cutting Plane Algorithm - End *********************

        //********************* Knapsack - Begin *********************
        private static List<double> ratios = new List<double>();
        private static List<int> rank = new List<int>();
        private static double[,] knapsackTableau1 = null;
        private static double[,] knapsackTableau2 = null;
        //private static double knapsackCounter = 1;
        //private static bool knapsackFlag = true;
        private static string knapsackHeader = ":\nx\t0/1\tLeft\t-\tTotal\tForced\n";
        //private static int counter = 0;
        private static double optimalValueKnapsack = 0;
        private static List<int> forcedVariables = new List<int>();

        public static string Knapsack(LinearProgrammingModel givenModel)
        {
            var sb = new StringBuilder();
            model = givenModel;
            ratios = RatioTest();

            List<string> list = new List<string>();
            for (int i = 0; i < model.ObjectiveCoefficients.Count; i++)
            {
                list.Add("x" + (i + 1));
            }

            sb.AppendLine("\t" + string.Join("\t", list));
            if (IsInteger(ratios[0]))
                sb.Append("zi/ci \t" + ratios[0]);
            else
                sb.Append("zi/ci \t" + ratios[0].ToString("F3"));

            for (int i = 1; i < ratios.Count; i++)
            {
                if (IsInteger(ratios[i]))
                    sb.Append("\t" + ratios[i]);
                else
                    sb.Append("\t" + ratios[i].ToString("F3"));
            }

            rank = GetRanks(ratios);
            sb.AppendLine("\nRank: \t" + string.Join("\t", rank));

            sb.AppendLine(firstKnapsack());

            while (true)
            {
                //counter++;
                //double[] variable = getSubProblemVariable(knapsackTableau1);
                sb.AppendLine(KnapsackBranchAndBound(getSubProblemVariable(knapsackTableau1)));
                if (forcedVariables.Count == 0)
                    forcedVariables.Add((int)getSubProblemVariable(knapsackTableau1)[0]);
                else if (forcedVariables[forcedVariables.Count - 1] == (int)getSubProblemVariable(knapsackTableau1)[0])
                    break;
                //MessageBox.Show(forcedVariables.Count.ToString());

                //Rest of the code here

                if ((getSubProblemVariable(knapsackTableau1)[0] == 0) || (forcedVariables.Count >= 5))
                    break;
                /*if (counter == 6)
                    break;*/
            }

            sb.AppendLine("Optimal Value = " + optimalValueKnapsack);

            return sb.ToString();
        }

        private static string KnapsackBranchAndBound(double[] variable)
        {
            var sb = new StringBuilder();

            knapsackTableau1 = MoveRow(knapsackTableau1, (int)variable[1]);
            knapsackTableau1[forcedVariables.Count, 1] = 0;
            for (int i = 0; i < knapsackTableau1.GetLength(0); i++)
            {
                rank[i] = (int)knapsackTableau1[i, 0];
                //MessageBox.Show(rank[i].ToString());
            }
            knapsackTableau1 = newKnapsack(knapsackTableau1, 1);

            string spHeading = string.Empty;
            if (forcedVariables.Count >= 0)
            {
                
                for (int i = 0; i <= forcedVariables.Count; i++)
                {
                    if (knapsackTableau1[i, 1] == 1)
                    {
                        spHeading += ".2";
                    }
                    else if (knapsackTableau1[i, 1] == 0)
                    {
                        spHeading += ".1";
                    }
                }
            }

            sb.AppendLine("Sub-Problem " + spHeading + ": x" + variable[0] + " = 0");
            string secondSPHeading = spHeading.Remove(spHeading.Length - 1);
            secondSPHeading += "2";
            sb.AppendLine("Sub-Problem " + secondSPHeading + ": x" + variable[0] + " = 1\n");

            sb.AppendLine("Sub-Problem " + spHeading + knapsackHeader + DisplayTableau(knapsackTableau1));
            if (getSubProblemVariable(knapsackTableau1)[0] == 0)
                sb.AppendLine(getKnapsackSolution(knapsackTableau1) + "\n");
            else
                sb.AppendLine("*****Not Optimal*****\n");

            knapsackTableau2 = knapsackTableau1;
            knapsackTableau2[forcedVariables.Count, 1] = 1;
            knapsackTableau2 = newKnapsack(knapsackTableau2, 1);

            spHeading = string.Empty;
            if (forcedVariables.Count >= 0)
            {

                for (int i = 0; i <= forcedVariables.Count; i++)
                {
                    if (knapsackTableau2[i, 1] == 1)
                    {
                        spHeading += ".2";
                    }
                    else if (knapsackTableau2[i, 1] == 0)
                    {
                        spHeading += ".1";
                    }
                }
            }

            sb.AppendLine("Sub-Problem " + spHeading + knapsackHeader + DisplayTableau(knapsackTableau2));
            if (getSubProblemVariable(knapsackTableau2)[0] == 0)
                sb.AppendLine(getKnapsackSolution(knapsackTableau2) + "\n");
            else
                sb.AppendLine("*****Not Optimal*****\n");

            if (getSubProblemVariable(knapsackTableau1)[0] == 0)
                knapsackTableau1 = knapsackTableau2;
            else if (getSubProblemVariable(knapsackTableau2)[0] == 0)
                knapsackTableau2 = knapsackTableau1;

            //MessageBox.Show(DisplayTableau(knapsackTableau1));

            return sb.ToString();
        }

        private static double[,] MoveRow(double[,] array, int rowNumber)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            // Create a new array to hold the result
            double[,] result = new double[rows, cols];

            // Copy the original array into the result array
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = array[i, j];
                }
            }

            // Find the last row with a "1" in the 6th column
            int lastOneRow = -1;
            for (int i = 0; i < rows; i++)
            {
                if (array[i, 5] == 1)
                {
                    lastOneRow = i;
                }
            }

            // If the specified row is already the last one, no need to move
            if (rowNumber == lastOneRow + 1)
            {
                result[rowNumber, 5] = 1; // Update the 6th column of the row
                result[rowNumber, 1] = 0;
                return result;
            }

            // Shift rows down from the position after the last "1" row to the row before the specified row
            for (int i = rowNumber; i > lastOneRow + 1; i--)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = array[i - 1, j];
                }
            }

            // Move the specified row to the correct position
            for (int j = 0; j < cols; j++)
            {
                result[lastOneRow + 1, j] = array[rowNumber, j];
            }

            // Change the 6th column value to 1 for the moved row
            result[lastOneRow + 1, 5] = 1;

            result[lastOneRow + 1, 1] = 0;

            return result;
        }

        private static double[,] newKnapsack(double[,] tableau, int StartFrom)
        {
            //var sb = new StringBuilder();
            //double[,] firstKnapsack = new double[ratios.Count, 5];
            bool flag = false;
            for (int i = 0; i < tableau.GetLength(0); i++)
            {
                tableau[i, 0] = rank[i];
                //tableau[i, 1] = 1;
                tableau[0, 2] = model.RightHandSides[0];
                tableau[i, 3] = model.Constraints[0][rank[i] - 1] * tableau[i, 1];
                tableau[i, 4] = tableau[i, 2] - tableau[i, 3];
                if (tableau[i, 4] == 0)
                    flag = true;
                if (i == tableau.GetLength(0) - 1)
                    break;
                if (flag)
                {
                    tableau[i + 1, 1] = 0;
                    tableau[i + 1, 2] = 0;
                    tableau[i, 3] = 0;
                    tableau[i, 4] = 0;
                }
                else
                    tableau[i + 1, 2] = tableau[i, 4];
            }

            return tableau;
        }

        private static string getKnapsackSolution(double[,] tableau)
        {
            double value = 0;
            for (int i = 0; i < tableau.GetLength(0); i++)
            {
                if (tableau[i, 1] == 1)
                value += model.ObjectiveCoefficients[(int)tableau[i, 0]-1];
            }

            if (value > optimalValueKnapsack)
                optimalValueKnapsack = value;

            return "z Value = " + value;
        }

        private static string firstKnapsack()
        {
            var sb = new StringBuilder();
            double[,] firstKnapsack = new double[ratios.Count, 6];
            for (int i = 0; i < firstKnapsack.GetLength(0); i++)
            {
                firstKnapsack[i, 0] = rank[i];
                firstKnapsack[i, 1] = 1;
                firstKnapsack[0, 2] = model.RightHandSides[0];
                firstKnapsack[i, 3] = model.Constraints[0][rank[i] - 1];
                firstKnapsack[i, 4] = firstKnapsack[i, 2] - firstKnapsack[i, 3];
                if (i == firstKnapsack.GetLength(0)-1)
                    break;
                firstKnapsack[i+1, 2] = firstKnapsack[i, 4];
                firstKnapsack[i, 5] = 0;
            }

            sb.AppendLine("\nSub-Problem 0" + knapsackHeader + DisplayTableau(firstKnapsack));
            knapsackTableau1 = firstKnapsack;

            return sb.ToString();
        }

        private static double[] getSubProblemVariable(double[,] tableau)
        {
            double[] variable = new double[2];
            variable[0] = 0;
            variable[1] = 0;
            for (int i = 0; i < tableau.GetLength(0); i++)
            {
                //MessageBox.Show(tableau[i, 4].ToString());
                if (tableau[i, 4] < 0)
                {
                    variable[0] = tableau[i, 0];
                    variable[1] = i;
                    //MessageBox.Show("Variable: " + variable[0] + "\nRow: " + variable[1]);
                    return variable;
                }
            }
            //MessageBox.Show("Variable: " + variable[0] + "\nRow: " + variable[1]);
            return variable;
        }

        private static List<double> RatioTest()
        {
            int cols = model.ObjectiveCoefficients.Count;
            double[,] tableau = KnapsackTableau();
            List<double> ratios = new List<double>();

            for (int i = 0; i < cols; i++)
            {
                ratios.Add(tableau[0, i] / tableau[1, i]);
            }

            return ratios;
        }

        private static double[,] KnapsackTableau()
        {
            int cols = model.ObjectiveCoefficients.Count;

            double[,] tableau = new double[2, cols];

            for (int i = 0; i < cols; i++)
            {
                tableau[0, i] = model.ObjectiveCoefficients[i];
                tableau[1, i] = model.Constraints[0][i];
            }

            return tableau;
        }

        static List<int> GetRanks(List<double> ratio)
        {
            // Get the indices of the sorted ratio list in descending order
            var sortedIndices = ratio
                .Select((value, index) => new { Value = value, Index = index })
                .OrderByDescending(x => x.Value)
                .Select(x => x.Index)
                .ToList();

            // Create a rank list with the same size as the ratio list
            List<int> rank = new List<int>(new int[ratio.Count]);

            // Assign ranks based on the sorted indices
            for (int i = 0; i < sortedIndices.Count; i++)
            {
                rank[sortedIndices[i]] = i + 1;
            }

            return rank;
        }
        //********************* Knapsack - End *********************
    }
}
