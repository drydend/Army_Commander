namespace Units.Models {
    public static class UnitsExtensions {
        public static int GetAliveFriendlyUnitsCount(this UnitsModel model) {
            int count = 0;
            
            for (int i = 0; i < model.all.count; i++) {
                if (model.all[i].group != GroupType.Player) {
                    continue;
                }
                
                if (model.all[i].currentHealth <= 0) {
                    continue;
                }
                
                count++;
            }
            
            return count;
        }
    }
}