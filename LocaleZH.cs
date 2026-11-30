using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using System.Collections.Generic;
using System.Linq;
using DistrictMod.Components;
using DistrictMod.Data;

namespace DistrictHeightPolicy
{
    // Simplified Chinese (zh-HANS) strings, translated from the en-US source.
    public class LocaleZH : IDictionarySource
    {
        private readonly Setting m_Setting;
        public LocaleZH(Setting setting)
        {
            m_Setting = setting;
        }
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "区域高度政策" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "主要" },

                { m_Setting.GetOptionGroupLocaleID(Setting.kHeightRangeGroup), "高度范围" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kBehaviorGroup), "行为" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kFallbackGroup), "兜底机制" },
                { m_Setting.GetOptionGroupLocaleID(Setting.kPlatterGroup),  "Platter 联动" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SmallMin)), "小型：最低高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SmallMax)), "小型：最高高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.MediumMin)), "中型：最低高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.MediumMax)), "中型：最高高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.LargeMin)), "大型：最低高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.LargeMax)), "大型：最高高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TallMin)), "高层：最低高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TallMax)), "高层：最高高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SuperTallMin)), "超高层：最低高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SuperTallMax)), "超高层：最高高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SkyscraperMin)), "摩天楼：最低高度（米）" },
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.SkyscraperMax)), "摩天楼：最高高度（米）" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.MaxRerolls)), "自动选定前最大重抽次数" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.MaxRerolls)), "地块生成的建筑被拒绝并重新抽取的次数上限，超过后 mod 放弃并保留当前生成的建筑" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.Fallback)), "兜底机制" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.Fallback)), "地块用完重抽次数后仍无法生成符合区域政策的建筑时如何处理" },
                { m_Setting.GetEnumValueLocaleID(FallbackMode.DezonePlot), "取消地块分区" },
                { m_Setting.GetEnumValueLocaleID(FallbackMode.KeepBuilding), "保留建筑" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DezoneNote)), "若没有符合所选政策或地块的建筑，将移除该分区。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnablePlatterIntegration)),  "启用 Platter 联动" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.EnablePlatterIntegration)),  "在 Platter 的工具面板里加一个“高度限制”区域，让单个地块也能有自己的高度政策。如果 Platter 更新后这个区域出错，可以关掉此项，片区高度政策不受影响。" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.CalibrateRanges)),  "按已安装资产校准" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.CalibrateRanges)),  "根据你已安装的可成长建筑的实际高度，重新计算六个高度区间，并把每条分界放在没有建筑的空档处。需要先载入城市。" },
                { m_Setting.GetOptionWarningLocaleID(nameof(Setting.CalibrateRanges)),  "这会用从已安装资产测得的数值覆盖你当前的高度区间。是否继续？" },

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.ResetToDefaults)), "恢复默认" },
                { m_Setting.GetOptionDescLocaleID(nameof(Setting.ResetToDefaults)), "将高度范围、最大重抽次数和兜底机制恢复为初始值" },
                { m_Setting.GetOptionWarningLocaleID(nameof(Setting.ResetToDefaults)), "这将覆盖你自定义的高度范围、重抽次数和兜底机制。是否继续？" },
            };
        }

        public void Unload()
        {

        }
    }
}
