namespace KJSMBuilder {
	static class BlockBuilder {
		public static string BuildBlock(AddonBlock block) {
			string ResultString = String.Empty;
			ResultString += $"event.create({GlobalData.Project.SystemName}:{block.SystemName})";
			ResultString += $".texture('{GlobalData.Project.SystemName}:block/{block.TextureName}')";
			ResultString += $".displayName('{block.DisplayName}')";

			if (block.Tooltip != "") {
				ResultString += $".tooltip('{block.Tooltip}')";
			}

			if (block.Hardness != 1.0f) {
				ResultString += $".hardness({block.Hardness})";
			}

			if (block.Resistance != 1.0f) {
				ResultString += $".resistance({block.Resistance})";
			}

			if (block.IsUnbreakable) {
				ResultString += ".unbreakable()";
			}

			if (block.LightLevel != 0.0f) {
				ResultString += $".lightLevel({block.LightLevel})";
			}

			switch (block.SoundType) {
				case BlockSoundTypes.wood:
					ResultString += ".woodSoundType()";
					break;

				case BlockSoundTypes.stone:
                    ResultString += ".stoneSoundType()";
                    break;

				case BlockSoundTypes.gravel:
                    ResultString += ".gravelSoundType()";
                    break;

				case BlockSoundTypes.grass:
                    ResultString += ".grassSoundType()";
                    break;

				case BlockSoundTypes.sand:
                    ResultString += ".sandSoundType()";
                    break;

				case BlockSoundTypes.crop:
                    ResultString += ".cropSoundType()";
                    break;

				case BlockSoundTypes.glass:
                    ResultString += ".glassSoundType()";
                    break;
			}

			if (block.IsOpaque) {
				ResultString += ".opaque(true)";
			}

			if (!block.IsFullBlock) {
				ResultString += ".fullBlock(false)";
			}

			if (!block.BoxSize.Equals(new BlockBox())) {
                ResultString += ".fullBlock(false)";
                ResultString += $".box({block.BoxSize.X0},{block.BoxSize.Y0},{block.BoxSize.Z0},{block.BoxSize.X1},{block.BoxSize.Y1},{block.BoxSize.Z1},{block.BoxSize.Scale16})";
            }

			if (block.IsRequiresTool) {
				ResultString += ".requiresTool(true)";
			}

			if (block.IsNoItem) {
				ResultString += ".noItem()";
			}

			if (block.IsNoCollision) {
				ResultString += ".noCollision()";
			}

			if (!block.IsSolid) {
				ResultString += ".notSolid()";
			}

			if (block.IsNoDrops) {
				ResultString += ".noDrops()";
			}

			if (block.Slipperiness != 0.6f) {
				ResultString += $".slipperiness({block.Slipperiness})";
			}

			if (block.SpeedFactor != 1.0f) {
				ResultString += $".speedFactor({block.SpeedFactor})";
			}

			if (block.JumpFactor != 1.0f) {
				ResultString += $".jumpFactor({block.JumpFactor})";
			}

			if (!block.IsRedstoneConductor) {
				ResultString += ".redstoneCondustor(false)";
			}

			ResultString += ";";
			return ResultString;
        }
	}
}