using System.Collections.Generic;

namespace Momo4Injection.Data.Metadata {
    internal static class ScriptsMetadata {
        internal static readonly Dictionary<string, int> ScriptData = new Dictionary<string, int>() {
            // Inventory Scripts
            { "gml_Script_inventoryAdd",            0x8F50EC},
            //{ "gml_Script_inventoryGive",           0x8F50F4}, // Has a custom hook.
            { "gml_Script_inventoryTake",           0x8F50FC},
            { "gml_Script_inventoryRefill",         0x8F5104},
            { "gml_Script_inventoryRefillItem",     0x8F510C},
            { "gml_Script_inventoryAddUses",        0x8F5114},
            { "gml_Script_inventoryClear",          0x8F511C},
            { "gml_Script_inventoryRemove",         0x8F5124},
            { "gml_Script_inventorySize",           0x8F519C},
            { "gml_Script_inventoryCount",          0x8F51A4},
            //{ "gml_Script_inventoryHasItem",        0x8F51AC},
            { "gml_Script_inventoryUnequipAll",     0x8F51C4},
            { "gml_Script_inventoryGiveAutoEquip",  0x8F51CC},
            // Equipment scripts
            { "gml_Script_equipGetUses",            0x8F512C},
            { "gml_Script_equipCanUse",             0x8F5134},
            { "gml_Script_equipUse",                0x8F513C},
            //{ "gml_Script_isEquipped",              0x8F5144},
            //{ "gml_Script_isEquippedOverride",      0x8F514C},
            // Item Scrtipts
            { "gml_Script_itemAddScript",           0x8F50E4},
            { "gml_Script_itemAdd",                 0x8F5154},
            { "gml_Script_itemAddKey",              0x8F515C},
            { "gml_Script_itemAddExt",              0x8F5164},
            { "gml_Script_itemUpdate",              0x8F516C},
            { "gml_Script_itemGetName",             0x8F5174},
            { "gml_Script_itemGetDesc",             0x8F517C},
            { "gml_Script_itemGetLore",             0x8F5184},
            { "gml_Script_itemGetType",             0x8F518C},
            { "gml_Script_itemGetUses",             0x8F5194},
            { "gml_Script_itemsReload",             0x8F51B4},
            //{ "gml_Script_itemCanUse",              0x8F51BC},
            // Shop Scripts
            { "gml_Script_shopCreate",              0x8F509C},
            { "gml_Script_shop_npc",                0x8F55A4},
            { "gml_Script_shop_2",                  0x8F55AC},
        };
    }
}