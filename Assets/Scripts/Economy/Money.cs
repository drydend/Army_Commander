using System;

namespace Economy {
    public struct Money : IEquatable<Money> {
        public MoneyType type;
        public int gold;
        public int silver;
        
        public Money(MoneyType type, int gold, int silver) {
            this.type = type;
            this.gold = gold;
            this.silver = silver;
        }
        
        public int TotalValue() => gold + silver;
        
        public bool IsZero() {
            if (type.HasFlag(MoneyType.Gold) && gold > 0)
                return false;
            
            if (type.HasFlag(MoneyType.Silver) && silver > 0)
                return false;
            
            return true;
        }
        
        public static Money operator +(Money a, Money b) {
            return new Money(a.type | b.type, a.gold + b.gold, a.silver + b.silver);
        }
        
        public static Money operator -(Money a, Money b) {
            return new Money(a.type | b.type, a.gold - b.gold, a.silver - b.silver);
        }
        
        public static Money operator -(Money a) {
            return new Money(a.type, -a.gold, -a.silver);
        }
        
        public static bool operator >(Money a, Money b) {
            if ((a.type & b.type) != a.type)
                return false;
            
            if (a.type.HasFlag(MoneyType.Gold) && a.gold <= b.gold)
                return false;
            
            if (a.type.HasFlag(MoneyType.Silver) && a.silver <= b.silver)
                return false;
            
            return true;
        }
        
        public static bool operator <(Money a, Money b) {
            if ((a.type & b.type) != a.type)
                return false;
            
            if (a.type.HasFlag(MoneyType.Gold) && a.gold >= b.gold)
                return false;
            
            if (a.type.HasFlag(MoneyType.Silver) && a.silver >= b.silver)
                return false;
            
            return true;
        }
        
        public static bool operator >=(Money a, Money b) {
            if ((a.type & b.type) != a.type)
                return false;
            
            if (a.type.HasFlag(MoneyType.Gold) && a.gold < b.gold)
                return false;
            
            if (a.type.HasFlag(MoneyType.Silver) && a.silver < b.silver)
                return false;
            
            return true;
        }
        
        public static bool operator <=(Money a, Money b) {
            if ((a.type & b.type) != a.type)
                return false;
            
            if (a.type.HasFlag(MoneyType.Gold) && a.gold > b.gold)
                return false;
            
            if (a.type.HasFlag(MoneyType.Silver) && a.silver > b.silver)
                return false;
            
            return true;
        }
        
        public static bool operator ==(Money a, Money b) {
            return a.type == b.type && a.gold == b.gold && a.silver == b.silver;
        }
        
        public static bool operator !=(Money a, Money b) {
            return !(a == b);
        }
        
        public bool Equals(Money other) {
            return this == other;
        }
        
        public override bool Equals(object obj) {
            return obj is Money other && Equals(other);
        }
        
        public override int GetHashCode() {
            return HashCode.Combine(type, gold, silver);
        }
        
        public override string ToString() {
            return $"Gold: {gold}, Silver: {silver}, Type: {type}";
        }
    }
}