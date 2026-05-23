using System.IO;

namespace KJSMBuilder {
	static class ItemBuilder {
		public static string BuildItem(AddonItem item) {
			string ResultString = String.Empty;
			if (item.Type != ItemTypes.basic) {
                ResultString += $"event.create(\'{GlobalData.Project.SystemName}:{item.SystemName}\', \'{item.Type}\')";
            } else {
                ResultString += $"event.create(\'{GlobalData.Project.SystemName}:{item.SystemName}\')";
            }
			ResultString += $".texture(\'{GlobalData.Project.SystemName}:item/{Path.GetFileNameWithoutExtension(item.TextureName)}\')";
			ResultString += $".displayName(\'{item.DisplayName}\')";

			if (item.Tooltip != "") {
                ResultString += $".tooltip(\'{item.Tooltip}\')";
            }

			if (item.IsGlowing) {
				ResultString += ".glow(true)";
			}

			if (item.MaxInStack != 64) {
				ResultString += $".maxStackSize({item.MaxInStack})";
			}

			if (item.Rarity != Rarity.common) {
				ResultString += $".rarity(\'{item.Rarity}\')";
			}

			if (item.Type != ItemTypes.basic) {
				ResultString += $".type(\'{item.Type}\')";
			}

			ResultString += ";";
			return ResultString;
		}
	}
}