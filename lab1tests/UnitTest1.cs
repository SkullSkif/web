namespace lab1tests;
using lab1.models;
public class UnitTest1
{

    [Fact]
        public void DefaultConstructor_InitializesCorrectValues()
        {
            
            var valera = new Valera();

            
            Assert.Equal(100, valera.Health);
            Assert.Equal(0, valera.Mana);
            Assert.Equal(0, valera.Joy);
            Assert.Equal(0, valera.Fatigue);
            Assert.Equal(0, valera.Cash);
        }

        [Fact]
        public void ParameterizedConstructor_InitializesCorrectValues()
        {
            
            var valera = new Valera(80, 50, 5, 30, 200);

            
            Assert.Equal(80, valera.Health);
            Assert.Equal(50, valera.Mana);
            Assert.Equal(5, valera.Joy);
            Assert.Equal(30, valera.Fatigue);
            Assert.Equal(200, valera.Cash);
        }

        [Fact]

        public void Health_SetOutOfRange_ClampsToValidRange()
        {
            var expected = 100;

            
            var testValera = new Valera();
            
            
            Assert.Equal(expected, testValera.Health);
        }

        [Fact]

        public void Mana_SetOutOfRange_ClampsToValidRange()
        {
            
            var valera = new Valera(100, 100, 0, 0, 0);

            var expected = 100;
            valera.Sing();

            Assert.Equal(expected, valera.Mana);
        }

        [Theory]
        [InlineData(15, 10)]   
        [InlineData(-15, -10)] 
        [InlineData(5, 5)]     
        public void Joy_SetOutOfRange_ClampsToValidRange(int input, int expected)
        {
            
            var valera = new Valera(100, 0, input, 0, 0);

            
            Assert.Equal(expected, valera.Joy);
        }

        [Theory]
        [InlineData(120, 100)] 
        [InlineData(-10, 0)]   
        [InlineData(50, 50)]   
        public void Fatigue_SetOutOfRange_ClampsToValidRange(int input, int expected)
        {
            
            var valera = new Valera(100, 0, 0, input, 0);

            
            Assert.Equal(expected, valera.Fatigue);
        }

        [Theory]
        [InlineData(-100, 0)]  
        [InlineData(50, 50)]   
        [InlineData(0, 0)]     
        public void Cash_SetNegative_SetsToZero(int input, int expected)
        {
            
            var valera = new Valera(100, 0, 0, 0, input);

            
            Assert.Equal(expected, valera.Cash);
        }

        [Theory]
        [InlineData(30, 5, true)]    
        [InlineData(60, 5, false)]   
        [InlineData(30, 15, false)]  
        [InlineData(60, 15, false)]  
        public void GoToWork_ConditionalExecution_ReturnsCorrectResult(int mana, int fatigue, bool expectedResult)
        {
            
            var valera = new Valera(100, mana, 0, fatigue, 0);

            
            var result = valera.GoToWork();

            
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void GoToWork_WhenConditionsMet_UpdatesProperties()
        {
            
            var valera = new Valera(100, 40, 5, 5, 100);

            
            var result = valera.GoToWork();

            
            Assert.True(result);
            Assert.Equal(0, valera.Joy);      
            Assert.Equal(10, valera.Mana);    
            Assert.Equal(200, valera.Cash);   
            Assert.Equal(75, valera.Fatigue); 
        }

        [Fact]
        public void TouchGrass_UpdatesProperties()
        {
            
            var valera = new Valera(100, 50, 0, 0, 0);

            
            valera.TouchGrass();

            
            Assert.Equal(1, valera.Joy);
            Assert.Equal(40, valera.Mana);    
            Assert.Equal(10, valera.Fatigue); 
        }

        [Fact]
        public void DrinkAndWatch_UpdatesProperties()
        {
            
            var valera = new Valera(100, 50, 5, 20, 100);

            
            valera.DrinkAndWatch();

            
            Assert.Equal(4, valera.Joy);       
            Assert.Equal(80, valera.Mana);     
            Assert.Equal(30, valera.Fatigue);  
            Assert.Equal(95, valera.Health);   
            Assert.Equal(80, valera.Cash);     
        }

        [Fact]
        public void GoToBar_UpdatesProperties()
        {
            
            var valera = new Valera(100, 50, 5, 20, 100);

            
            valera.GoToBar();

            
            Assert.Equal(6, valera.Joy);       
            Assert.Equal(80, valera.Mana);     
            Assert.Equal(30, valera.Fatigue);  
            Assert.Equal(95, valera.Health);   
            Assert.Equal(80, valera.Cash);     
        }

        [Fact]
        public void DrinkWithMarg_UpdatesProperties()
        {
            
            var valera = new Valera(100, 10, 0, 10, 200);

            
            valera.DrinkWithMarg();

            
            Assert.Equal(5, valera.Joy);        
            Assert.Equal(100, valera.Mana);     
            Assert.Equal(90, valera.Fatigue);   
            Assert.Equal(20, valera.Health);    
            Assert.Equal(50, valera.Cash);      
        }

        [Fact]
        public void Sing_WhenManaBetween40And70_IncreasesCashBy60()
        {
            
            var valera = new Valera(100, 50, 0, 0, 100);

            
            valera.Sing();

            
            Assert.Equal(1, valera.Joy);        
            Assert.Equal(60, valera.Mana);      
            Assert.Equal(20, valera.Fatigue);   
            Assert.Equal(160, valera.Cash);     
        }

        [Fact]
        public void Sing_WhenManaNotBetween40And70_IncreasesCashBy10()
        {
            
            var valera = new Valera(100, 30, 0, 0, 100);

            
            valera.Sing();

            
            Assert.Equal(1, valera.Joy);        
            Assert.Equal(40, valera.Mana);      
            Assert.Equal(20, valera.Fatigue);   
            Assert.Equal(110, valera.Cash);     
        }

        [Theory]
        [InlineData(20, 10, 0, 0)]  
        [InlineData(80, 100, -3, 30)]   
        [InlineData(50, 100, 0, 0)]     
        public void Sleep_UpdatesPropertiesBasedOnMana(int initialMana, int expectedHealth, int expectedJoy, int expectedMana)
        {
            
            var valera = new Valera(100, initialMana, 0, 100, 0);

            
            valera.Sleep();

            
            Assert.Equal(expectedHealth, valera.Health);
            Assert.Equal(expectedJoy, valera.Joy);
            Assert.Equal(expectedMana, valera.Mana); 
            Assert.Equal(30, valera.Fatigue);        
        }

        [Fact]
        public void ChangesThroughMethods()
        {
            
            var valera = new Valera();

            
            valera.TouchGrass();

            
            Assert.Equal(1, valera.Joy);
            Assert.Equal(0, valera.Mana); 
        }

        [Fact]
        public void ComplexScenario_MultipleActions()
        {
            
            var valera = new Valera();

            
            valera.TouchGrass();
            valera.TouchGrass();
            valera.GoToBar();

            
            Assert.Equal(3, valera.Joy);       
            Assert.Equal(30, valera.Mana);     
            Assert.Equal(30, valera.Fatigue);  
            Assert.Equal(95, valera.Health);   
            Assert.Equal(0, valera.Cash);    
        }
}
