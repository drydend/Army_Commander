namespace PlayerLevel.Models {
    public static class PlayerLevelExtensions {
        public static bool IsMaxLevel(this PlayerLevelModel model) {
            return model.level.value >= model.levelConfigs.Length;
        }
    }
}