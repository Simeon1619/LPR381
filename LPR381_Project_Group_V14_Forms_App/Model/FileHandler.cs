using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LPR381_Project
{
    internal class FileHandler
    {
        public static LinearProgrammingModel ReadInputFile(string filePath)
        {
            var model = new LinearProgrammingModel();
            var lines = new string[0];
            try
            {
                lines = File.ReadAllLines(filePath);
            }
            catch (Exception e)
            {
                MessageBox.Show("Exception: " + e.Message);
                throw;
            }

            var firstLine = lines[0].Split(' ');
            model.IsMaximization = firstLine[0] == "max";
            for (int i = 1; i < firstLine.Length; i += 1)
            {
                var coefficient = double.Parse(firstLine[i]);//.Substring(1));
                model.ObjectiveCoefficients.Add(coefficient);
            }

            for (int i = 1; i < lines.Length - 1; i++)
            {
                var line = lines[i].Split(' ');
                var coefficients = new List<double>();
                for (int j = 0; j < line.Length - 2; j += 1)
                {
                    var coefficient = double.Parse(line[j]);//.Substring(1));
                    if (!model.IsMaximization && line[line.Length - 2] == ">=")
                    {
                        coefficient *= -1;
                    }
                    coefficients.Add(coefficient);
                }
                model.Constraints.Add(coefficients);
                model.ConstraintSigns.Add(line[line.Length - 2]);
                if (!model.IsMaximization && line[line.Length - 2] == ">=")
                    model.RightHandSides.Add(double.Parse(line[line.Length - 1]) * -1);
                else
                    model.RightHandSides.Add(double.Parse(line[line.Length - 1]));
            }

            var lastLine = lines[lines.Length-1].Split(' ');
            foreach (var type in lastLine)
            {
                model.VariableTypes.Add(type);
            }

            return model;
        }

        public static void WriteOutputFile(string filePath, string content)
        {
            File.WriteAllText(filePath, content);
        }
    }
}
