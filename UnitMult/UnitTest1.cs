using UnitMult;
using Xunit;

namespace UnitMult
{
    public class UnitTest1
    {
        private readonly Multiplication _multiplication = new Multiplication();
        [Fact]
        public void Test1()
        {
            Assert.Equal(1,1);
        }

        [Theory]
        [InlineData(10, 7)]
        public void Test2(int a, int b)
        {
            int resultInt = a * b;

            int result = _multiplication.MultOne(a, b);
            Assert.Equal(resultInt, result);
        }
        [Theory]
        [InlineData(10, 7)]
        public void Test3(int a, int b)
        {
            int resultInt = a * b;

            int result = _multiplication.MultTwo(a, b);
            Assert.Equal(resultInt, result);
        }
        [Theory]
        [InlineData(10, 7)]
        public void Test4(double a, double b)
        {
            double resultInt = a * b;

            double result = _multiplication.MultThree(a, b);
            Assert.Equal(resultInt, result, 0);
        }
        [Theory]
        [InlineData(10, 7)]
        public void Test5(double a, double b)
        {
            double resultInt = a * b;

            double result = _multiplication.MultFour(a, b);
            Assert.Equal(resultInt, result);
        }
        [Theory]
        [InlineData(10, 7)]
        public void Test6(int a, int b)
        {
            int resultInt = a * b;

            int result = _multiplication.MultFive(a, b);
            Assert.Equal(resultInt, result);
        }
    }
}