using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPR381_Project
{
    internal class LinearProgrammingModel
    {
        public bool IsMaximization { get; set; }
        public List<double> ObjectiveCoefficients { get; set; }
        public List<List<double>> Constraints { get; set; }
        public List<double> RightHandSides { get; set; }
        public List<string> ConstraintSigns { get; set; }
        public List<string> VariableTypes { get; set; }

        public LinearProgrammingModel()
        {
            ObjectiveCoefficients = new List<double>();
            Constraints = new List<List<double>>();
            RightHandSides = new List<double>();
            ConstraintSigns = new List<string>();
            VariableTypes = new List<string>();
        }
    }
}
