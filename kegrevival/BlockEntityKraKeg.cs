using System;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace kegrevivedagain
{
    public class BlockEntityKraKeg : BlockEntityLiquidContainer
    {
        private ICoreAPI api;
        private BlockKraKeg ownBlock;
        public float MeshAngle;
        private const float KEG_EFFICIENCY = 0.6f;

        public override string InventoryClassName => "keg";

        public BlockEntityKraKeg()
        {
            this.inventory = new InventoryGeneric(1, (string)null, (ICoreAPI)null, (NewSlotDelegate)null);
            inventory.BaseWeight = 1.0f;
            inventory.OnGetSuitability = GetSuitability;

        }

        private float GetSuitability(ItemSlot sourceSlot, ItemSlot targetSlot, bool isMerge)
        {
            //Same as BE Barrels get suitability
            if (targetSlot == inventory[1])
            {
                if (inventory[0].StackSize > 0)
                {
                    ItemStack currentStack = inventory[0].Itemstack;
                    ItemStack testStack = sourceSlot.Itemstack;
                    if (currentStack.Collectible.Equals(currentStack, testStack, GlobalConstants.IgnoredStackAttributes)) return -1;
                }
            }

            // normal behavior
            return (isMerge ? (inventory.BaseWeight + 3) : (inventory.BaseWeight + 1)) + (sourceSlot.Inventory is InventoryBasePlayer ? 1 : 0);
        }

        public override void Initialize(ICoreAPI api)
        {
            base.Initialize(api);
            this.api = api;
            this.ownBlock = this.Block as BlockKraKeg;
            if (api.Side != EnumAppSide.Client) return;
            MarkDirty(true, (IPlayer)null);

            //Add the now private function to be called on each update (since Inventory_OnAquireTransitionSpeed has been deprecated grumble grumble)
            inventory.OnAcquireTransitionSpeed += Inventory_OnAcquireTransitionSpeed;
        }

        private float Inventory_OnAcquireTransitionSpeed(
          EnumTransitionType transType,
          ItemStack stack,
          float baseMul)
        {
            return KEG_EFFICIENCY;
        }

        public override void OnBlockBroken(IPlayer byPlayer = null)
        {
        }

        public override void OnBlockPlaced(ItemStack byItemStack = null)
        {
            base.OnBlockPlaced(byItemStack);
            if (api.Side != EnumAppSide.Client)
                return;
            MarkDirty(true, (IPlayer)null);
        }

        public override bool OnTesselation(ITerrainMeshPool mesher, ITesselatorAPI tesselator)
        {
            tesselator.TesselateBlock(Block, out MeshData mesh);
            Vec3f rotationOrigin = new(0.5f, 0.5f, 0.5f);
            mesh.Rotate(rotationOrigin, 0f, MeshAngle, 0f);
            mesher.AddMeshData(mesh);

            return true;
        }

        public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldForResolving)
        {
            base.FromTreeAttributes(tree, worldForResolving);
            MeshAngle = tree.GetFloat("meshAngle", MeshAngle);
            if (api == null || api.Side != EnumAppSide.Client)
                return;
            MarkDirty(true, null);
        }

        public override void ToTreeAttributes(ITreeAttribute tree)
        {
            base.ToTreeAttributes(tree);
            tree.SetFloat("meshAngle", MeshAngle);
        }

        public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
        {
            ItemSlot itemSlot = inventory[0];
            if (itemSlot.Empty)
                dsc.AppendLine(Lang.Get("Empty", Array.Empty<object>()));
            else
                dsc.AppendLine(Lang.Get("Contents: {0}x{1}", new object[2]
                {
                    itemSlot.Itemstack.StackSize,
                    itemSlot.Itemstack.GetName()
                }));
        }
    }
}