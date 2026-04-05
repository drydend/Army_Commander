using Reactivity.Fields;

namespace AreaTriggers.Models {
    public interface IAreaTrigger {
        InputListener onPlayerEnter { get; set; }
        InputListener onPlayerExit { get; set; }
    }
}