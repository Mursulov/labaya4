using Xunit;
using MyLibrary;

namespace MyLibrary.Tests
{
    public class MatrixTests
    {
        [Fact]
        public void Add_Works()
        {
            var a = new MyMatrix(new double[,]{{1,2},{3,4}});
            var b = new MyMatrix(new double[,]{{5,6},{7,8}});
            var sum = a + b;
            Assert.Equal(6, sum[0,0]);
        }
    }
}
