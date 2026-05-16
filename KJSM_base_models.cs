namespace KJSMBuilder {
	public class KJSMProject {
		public string Name { get; set; } = "New Project";
		public string SystemName { get; set; } = "new_project";
		public string AuthorName { get; set; } = "Author";
		public string MCVersion { get; set; } = "1.20";
		public List<AddonItem> AddonItems { get; set; } = [];
		public List<AddonBlock> AddonBlocks { get; set; } = [];
	}

	public class AddonBlock {
		public string SystemName { get; set; } = "new_block";
		public string DisplayName { get; set; } = "New Block";
        public string Tooltip { get; set; } = string.Empty;
        public string TextureName { get; set; } = string.Empty;
		public float Hardness { get; set; } = 1.0f;
		public float Resistance { get; set; } = 1.0f;
		public bool IsUnbreakable { get; set; } = false;
		public float LightLevel { get; set; } = 0.0f;
		public BlockSoundTypes SoundType { get; set; } = BlockSoundTypes.no;
		public bool IsOpaque { get; set; } = false;
		public bool IsFullBlock { get; set; } = true; // !!!!!
        public BlockBox BoxSize { get; set; } = new(); // !!!!!
		public bool IsRequiresTool { get; set; } = false;
		public bool IsNoItem { get; set; } = false;
		public bool IsNoCollision { get; set; } = false;
		public bool IsSolid { get; set; } = true;
		public bool IsNoDrops { get; set; } = false;
		public float Slipperiness { get; set; } = 0.6f;
		public float SpeedFactor { get; set; } = 1.0f;
		public float JumpFactor { get; set; } = 1.0f;
		public bool IsRedstoneConductor { get; set; } = true;
    }

	public class AddonItem {
		public string SystemName { get; set; } = "new_item";
		public string DisplayName { get; set; } = "New Item";
		public string Tooltip { get; set; } = string.Empty;
		public string TextureName { get; set; } = string.Empty;
		public int MaxInStack { get; set; } = 64;
		public bool IsGlowing { get; set; } = false;
		public Rarity Rarity { get; set; } = Rarity.common;
		public ItemTypes Type { get; set; } = ItemTypes.basic;
	}

	public class BlockBox {
		public float X0 { get; set; } = 0.0f;
		public float Y0 { get; set; } = 0.0f;
		public float Z0 { get; set; } = 0.0f;
		public float X1 { get; set; } = 16.0f;
		public float Y1 { get; set; } = 16.0f;
		public float Z1 { get; set; } = 16.0f;
		public bool Scale16 { get; set; } = true;
	}

	public enum ItemTypes {
		basic,
		sword,
		pickaxe,
		axe,
		shovel,
		shears,
		hoe,
		helmet,
		chestplate,
		leggins,
		boots
	}

	public enum BlockTypes {
		basic,
		slab,
		stairs,
		fence,
		fence_gate,
		pressure_plate,
		wall,
		button,
		falling,
		crop,
		cardinal,
		detector
	}

	public enum BlockSoundTypes {
		no,
		wood,
		stone,
		gravel,
		grass,
		sand,
		crop,
		glass
	}

	public enum ToolTiers {
		wood,
		stone,
		iron,
		gold,
		diamond,
		netherite
	}

	public enum ArmorTiers {
		leather,
		chainmail,
		iron,
		gold,
		diamond,
		turtle,
		netherite
	}

	public enum VanillaCreativeTabsIDs {
		search,
		buildingBlocks,
		decorations,
		redstone,
		transportation,
		misc,
		food,
		tools,
		combat,
		brewing
	}

	public enum Rarity {
		common,
		uncommon,
		rare,
		epic
	}
}