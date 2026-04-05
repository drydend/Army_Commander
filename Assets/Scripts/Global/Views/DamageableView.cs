namespace Global.Views {
    public class DamageableView : View{
        public IDamageable damageable { get; private set; }
        
        public void Construct(IDamageable damageable) {
            this.damageable = damageable;
        }
    }
}