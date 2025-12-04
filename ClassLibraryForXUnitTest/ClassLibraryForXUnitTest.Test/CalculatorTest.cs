using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using ClassLibraryForXUnitTest;

namespace ClassLibraryForXUnitTest.Test
{
    public class CalculatorTest
    {
        private readonly Calculator calculator;
        public Mock<ICalculatorService> MyMock { get; set; }

        public CalculatorTest(Calculator calculator)
        {
            MyMock = new Mock<ICalculatorService>();
            //this.calculator = new Calculator(MyMock.Object);
        }

        [Fact]
        public void AddTest () 
        {
            //Arrange
            int a = 5;
            int b = 10;

            //var calculator = new Calculator();

            //Act 
            var total = calculator.Add(a, b);

            //Assert
            
            Assert.Equal(15, total);
            //Assert.NotEqual(14, total);

            ////assertin daxili methodlari -->>

            //string nullableString = null;
            //Assert.Null(nullableString);
            //Assert.NotNull("a");

            //Assert.Contains("Adil", "Adil geldi");
            //Assert.DoesNotContain("Yusif", "Adil geldi");

            //List<string> Names = new() { "Adil", "Yusif", "Tahir" };
            //Assert.Contains(Names, x=>x == "Adil");

            //Assert.True(total == 15);
            //Assert.False(total == 16);

            //string regex = "^Adil";
            //Assert.Matches(regex, "Adil geldi");
            //Assert.DoesNotMatch(regex, "Cavid getdi");

            //Assert.StartsWith("1", "123");
            //Assert.EndsWith("3", "123");

            //Assert.Empty(new List<string>());
            //Assert.NotEmpty(new List<string>() { "a","b" ,"c"});

            //Assert.InRange(b, a, 15);
            //Assert.NotInRange(a, b, 15);

            //List<int> num = new List<int>() {1};
            //Assert.Single(num);


            //Assert.IsType<string>("Adil");
            //Assert.IsNotType<string>(1);

            ////IsAssignableFrom methodunda mutleq bir birinden toreye bilen classlar tipler olmalidir
            //Assert.IsAssignableFrom<IEnumerable<string>>(new List<string>());

        }

        [Theory]
        [InlineData(3,4,7)]
        //[InlineData(10, 2, 12)]
        public void Add_SimpleValues_ReturnTotalValue(int a ,int b , int expectedTotal )
        {
            //Calculator calculator = new ();

            //Mock<ICalculatorService> mymock = new Mock<ICalculatorService>();
            MyMock.Setup(x => x.Add(a, b)).Returns(expectedTotal);


            int actualTotal = calculator.Add(a, b);
            Assert.Equal (expectedTotal, actualTotal);

            MyMock.Verify(x => x.Add(a, b), Times.Once);  //verify ile nece sefer istifade olunmasini yoxlaya bilirik
        }


        [Theory]
        [InlineData(3, 4, 12)]
        public void Multiply_SimpleValues_ReturnsResult(int a ,int b ,int expectedTotal)
        {
            MyMock.Setup(x => x.Multiply(a, b)).Returns(expectedTotal);

            Assert.Equal(12,calculator.Multiply(a, b));
        }


        [Theory]
        [InlineData(3, 5, 15)]
        public void Multiply_AnyValues_ReturnsResult(int a, int b, int expectedTotal)
        {
            int actualMultiply = 0;
            MyMock.Setup(x => x.Multiply(It.IsAny<int>(), It.IsAny<int>())).Callback<int,int>((x,y) => actualMultiply = x*y);

            calculator.Multiply(a, b);

            Assert.Equal(expectedTotal, actualMultiply);

            calculator.Multiply(5, 20);
            Assert.Equal(100, actualMultiply);

        }


        [Theory]
        [InlineData(0, 5)]
        public void Multiply_ZeroValue_ReturnZero(int a, int b)
        {
            
            MyMock.Setup(x => x.Multiply(a, b)).Throws(new Exception("ur value cant be zero"));

            //hansi xeta donduyunu test edirik
            Exception exception = Assert.Throws<Exception>(() => calculator.Multiply(a, b));

            Assert.Equal("ur value cant be zero", exception.Message);
        }


        //section 5 ders 3
    }
}
