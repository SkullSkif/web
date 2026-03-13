using System.ComponentModel.DataAnnotations;

namespace lab1.Models
{
    public class Valera
    {
        [Key]
        public int Id { get; set; }
        
        private int _health;
        private int _mana;
        private int _joy;
        private int _fatigue;
        private int _cash;

        public Valera()
        {
            _health = 100;
            _mana = 0;
            _joy = 0;
            _fatigue = 0;
            _cash = 0;
        }
        
        public Valera(int health, int mana, int joy, int fatigue, int cash)
        {
            this.Health = health;
            this.Mana = mana;
            this.Joy = joy;
            this.Fatigue = fatigue;
            this.Cash = cash;
        }

        public int Health
        {
            get { return _health; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _health = value;
                }
                else if (value < 0)
                {
                    _health = 0;
                }
                else
                {
                    _health = 100;
                }
            }
        }
        
        public int Mana
        {
            get { return _mana; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _mana = value;
                }
                else if (value < 0)
                {
                    _mana = 0;
                }
                else
                {
                    _mana = 100;
                }
            }
        }
        
        public int Joy
        {
            get { return _joy; }
            set
            {
                if (value >= -10 && value <= 10)
                {
                    _joy = value;
                }
                else if (value < -10)
                {
                    _joy = -10;
                }
                else
                {
                    _joy = 10;
                }
            }
        }
        
        public int Fatigue
        {
            get { return _fatigue; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _fatigue = value;
                }
                else if (value < 0)
                {
                    _fatigue = 0;
                }
                else
                {
                    _fatigue = 100;
                }
            }
        }
        
        public int Cash
        {
            get { return _cash; }
            set
            {
                if (value >= 0)
                {
                    _cash = value;
                }
                else
                {
                    _cash = 0;
                }
            }
        }

        public bool GoToWork()
        {
            if (_mana < 50 && _fatigue < 10)
            {
                Joy -= 5;
                Mana -= 30;
                Cash += 100;
                Fatigue += 70;
                return true;
            }
            return false;
        }
        
        public void TouchGrass()
        {
            Joy += 1;
            Mana -= 10;
            Fatigue += 10;
        }
        
        public void DrinkAndWatch()
        {
            Joy -= 1;
            Mana += 30;
            Fatigue += 10;
            Health -= 5;
            Cash -= 20;
        }
        
        public void GoToBar()
        {
            Joy += 1;
            Mana += 60;
            Fatigue += 40;
            Health -= 10;
            Cash -= 100;
        }
        
        public void DrinkWithMarg()
        {
            Joy += 5;
            Health -= 80;
            Mana += 90;
            Fatigue += 80;
            Cash -= 150;
        }
        
        public void Sing()
        {
            Joy += 1;
            Mana += 10;
            
            int originalMana = _mana - 10; 
            
            if (originalMana > 40 && originalMana < 70)
                Cash += 50;
                
            Cash += 10;
            Fatigue += 20;
        }
        
        public void Sleep()
        {
            if (_mana < 30)
                Health += 90;
                
            if (_mana > 70)
                Joy -= 3;
                
            Mana -= 50;
            Fatigue -= 70;
        }
public int? UserId { get; set; }
public User? User { get; set; }
    }
    
}