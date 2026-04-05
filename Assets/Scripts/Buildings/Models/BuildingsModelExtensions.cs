using Buildings.Views;

namespace Buildings.Models {
    public static class BuildingsModelExtensions {
        public static BuildingModel GetModel(this BuildingsModel model, BuildingView view) {
            for (int modelId = 0; modelId < model.all.count; modelId++) {
                if (model.all[modelId].view == view) {
                    return model.all[modelId];
                }
            }
            
            return null;
        }
    }
}