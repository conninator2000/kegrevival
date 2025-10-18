using Vintagestory.API.Common;

namespace kegrevivedagain
{
    public class kegrevivedagainModSystem : ModSystem
    {
        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            api.RegisterBlockClass("BlockKraKeg", typeof(BlockKraKeg));
            api.RegisterBlockEntityClass("BlockKraKegEntity", typeof(BlockEntityKraKeg));
        }
    }
}
