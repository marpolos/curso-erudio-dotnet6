using Microsoft.AspNetCore.Mvc;

namespace CalculatorWithASPNet.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public IActionResult Sum(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                var sum = ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber);
                return Ok(sum.ToString());
            }
            return BadRequest("Invalid Input");
        }

        [HttpGet("sub/{firstNumberSub}/{secondNumberSub}")]
        public IActionResult Subtraction(string firstNumberSub, string secondNumberSub)
        {
            if (IsNumeric(firstNumberSub) && IsNumeric(secondNumberSub))
            {
                var substraction = ConvertToDecimal(firstNumberSub) - ConvertToDecimal(secondNumberSub);
                return Ok(substraction.ToString());
            }
            return BadRequest("Invalid Input");
        }

        [HttpGet("mult/{firstNumber}/{secondNumber}")]
        public IActionResult Multiplication(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                var multiplication = ConvertToDecimal(firstNumber) * ConvertToDecimal(secondNumber);
                return Ok(multiplication.ToString());
            }
            return BadRequest("Invalid Input");
        }

        [HttpGet("div/{firstNumber}/{secondNumber}")]
        public IActionResult Division(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                var division = ConvertToDecimal(firstNumber) / ConvertToDecimal(secondNumber);
                return Ok(division.ToString());
            }
            return BadRequest("Invalid Input");
        }

        [HttpGet("sqrt/{squareNumber}")]
        public IActionResult Get(string squareNumber)
        {
            if (IsNumeric(squareNumber))
            {
                var squareRoot = Math.Sqrt(ConvertToDouble(squareNumber));
                return Ok(squareRoot.ToString());
            }
            return BadRequest("Invalid Input");
        }



        [HttpGet("high/{baseNumber}/{expoenteNumber}")]
        public IActionResult High(string baseNumber, string expoenteNumber)
        {
            if (IsNumeric(baseNumber) && IsNumeric(expoenteNumber))
            {
                var high = Math.Pow(ConvertToDouble(baseNumber), ConvertToDouble(expoenteNumber));
                return Ok(high.ToString());
            }
            return BadRequest("Invalid Input");
        }

        private bool IsNumeric(string strNumber)
        {
            double number;
            var isNumber = double.TryParse(strNumber,
                System.Globalization.NumberStyles.Any, 
                System.Globalization.NumberFormatInfo.InvariantInfo,
                out number);
            return isNumber;
        }

        private decimal ConvertToDecimal(string strNumber)
        {
            decimal decimalValue;
            if(decimal.TryParse(strNumber, out decimalValue))
                return decimalValue;
            return 0;
        }

        private double ConvertToDouble(string strNumber)
        {
            double doubleValue;
            if (double.TryParse(strNumber, out doubleValue))
                return doubleValue;
            return 0;
        }
    }
}
