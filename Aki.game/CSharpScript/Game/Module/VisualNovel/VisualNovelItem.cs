using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Dialogue;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelItem
{
	public int Id { get; }

	public ETalkItemType Type
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public int SpeakerId { get; }

	public string TextKey { get; }

	public int? TextId { get; }

	public bool PlayVoice { get; }

	public string Interjection { get; private set; } = string.Empty;

	public string QuestionTextKey { get; private set; }

	public float DialogueDelay { get; private set; }

	public float ClickProtectionTime { get; }

	public bool ClickShowFull { get; private set; }

	public int? PlotKeyId { get; private set; }

	public int? ReadPlotKeyId { get; internal set; }

	public Nullable OptionInteractionType { get; private set; }

	public EVisualNovelOptionGroupType OptionGroupType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public IVisualNovelBackgroundBase? BackgroundConfig { get; private set; }

	public IVisualNovelCgBase? CgConfig { get; private set; }

	public IReadOnlyList<IVisualNovelPerformanceBase> StartPerformances { get; private set; } = Array.Empty<IVisualNovelPerformanceBase>();

	public IReadOnlyList<IVisualNovelPerformanceBase> EndPerformances { get; private set; } = Array.Empty<IVisualNovelPerformanceBase>();

	public IReadOnlyList<VisualNovelOption> Options { get; }

	private VisualNovelItem(DialogueItem item)
	{
		ITalkItem config = item.Config;
		Id = config.Id;
		SpeakerId = config.WhoId.GetValueOrDefault();
		TextKey = config.TidTalk ?? string.Empty;
		TextId = config.TextId;
		PlayVoice = config.PlayVoice == true;
		QuestionTextKey = TextKey;
		ClickProtectionTime = Math.Max(config.WaitTime.GetValueOrDefault(), 0f);
		Options = CreateOptions(item.Options);
	}

	public static VisualNovelItem? Create(DialogueItem item)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		VisualNovelItem visualNovelItem = new VisualNovelItem(item);
		ITalkItem config = item.Config;
		ITalkItemVisualNovelTalk val = (ITalkItemVisualNovelTalk)(object)((config is ITalkItemVisualNovelTalk) ? config : null);
		if (val == null)
		{
			ITalkItemVisualNovelNarration val2 = (ITalkItemVisualNovelNarration)(object)((config is ITalkItemVisualNovelNarration) ? config : null);
			if (val2 == null)
			{
				ITalkItemVisualNovelCenterText val3 = (ITalkItemVisualNovelCenterText)(object)((config is ITalkItemVisualNovelCenterText) ? config : null);
				if (val3 == null)
				{
					ITalkItemVisualNovelNoTextItem val4 = (ITalkItemVisualNovelNoTextItem)(object)((config is ITalkItemVisualNovelNoTextItem) ? config : null);
					if (val4 == null)
					{
						ITalkItemVisualNovelOption val5 = (ITalkItemVisualNovelOption)(object)((config is ITalkItemVisualNovelOption) ? config : null);
						if (val5 == null)
						{
							return null;
						}
						visualNovelItem.Type = (ETalkItemType)16;
						IVisualNovelOptionGroupConfigBase optionGroup = val5.OptionGroup;
						visualNovelItem.OptionGroupType = (EVisualNovelOptionGroupType)((optionGroup == null) ? 1 : ((int)optionGroup.Type));
						visualNovelItem.BackgroundConfig = val5.VisualNovelBackgroundConfig;
						visualNovelItem.QuestionTextKey = (string.IsNullOrEmpty(val5.TidCustomDescText) ? visualNovelItem.TextKey : val5.TidCustomDescText);
						visualNovelItem.OptionInteractionType = val5.OptionInteractionType;
						visualNovelItem.PlotKeyId = val5.PlotKeyId;
						visualNovelItem.CgConfig = val5.CgConfig;
					}
					else
					{
						visualNovelItem.Type = (ETalkItemType)14;
						IVisualNovelOptionGroupConfigBase optionGroup2 = val4.OptionGroup;
						visualNovelItem.OptionGroupType = (EVisualNovelOptionGroupType)((optionGroup2 != null) ? ((int)optionGroup2.Type) : 0);
						visualNovelItem.BackgroundConfig = val4.VisualNovelBackgroundConfig;
						visualNovelItem.OptionInteractionType = val4.OptionInteractionType;
						visualNovelItem.PlotKeyId = val4.PlotKeyId;
						visualNovelItem.CgConfig = val4.CgConfig;
						visualNovelItem.StartPerformances = val4.StartPerformances ?? new List<IVisualNovelPerformanceBase>();
						visualNovelItem.EndPerformances = val4.EndPerformances ?? new List<IVisualNovelPerformanceBase>();
					}
				}
				else
				{
					visualNovelItem.Type = (ETalkItemType)17;
					IVisualNovelOptionGroupConfigBase optionGroup3 = val3.OptionGroup;
					visualNovelItem.OptionGroupType = (EVisualNovelOptionGroupType)((optionGroup3 != null) ? ((int)optionGroup3.Type) : 0);
					visualNovelItem.OptionInteractionType = val3.OptionInteractionType;
					visualNovelItem.PlotKeyId = val3.PlotKeyId;
				}
			}
			else
			{
				visualNovelItem.Type = (ETalkItemType)15;
				IVisualNovelOptionGroupConfigBase optionGroup4 = val2.OptionGroup;
				visualNovelItem.OptionGroupType = (EVisualNovelOptionGroupType)((optionGroup4 != null) ? ((int)optionGroup4.Type) : 0);
				visualNovelItem.BackgroundConfig = val2.VisualNovelBackgroundConfig;
				visualNovelItem.ApplyTextConfig(val2.DialogDelay, val2.ClickShowFull, val2.OptionInteractionType, val2.PlotKeyId, val2.CgConfig, val2.StartPerformances, val2.EndPerformances);
			}
		}
		else
		{
			visualNovelItem.Type = (ETalkItemType)13;
			IVisualNovelOptionGroupConfigBase optionGroup5 = val.OptionGroup;
			visualNovelItem.OptionGroupType = (EVisualNovelOptionGroupType)((optionGroup5 != null) ? ((int)optionGroup5.Type) : 0);
			visualNovelItem.Interjection = val.Interjection ?? string.Empty;
			visualNovelItem.BackgroundConfig = val.VisualNovelBackgroundConfig;
			visualNovelItem.ApplyTextConfig(val.DialogDelay, val.ClickShowFull, val.OptionInteractionType, val.PlotKeyId, val.CgConfig, val.StartPerformances, val.EndPerformances);
			visualNovelItem.AddCharacterStartPerformance(val.Transform, val.RoleConfig);
		}
		return visualNovelItem;
	}

	public VisualNovelOption? GetOption(int sourceIndex)
	{
		foreach (VisualNovelOption option in Options)
		{
			if (option.SourceIndex == sourceIndex)
			{
				return option;
			}
		}
		return null;
	}

	public Nullable GetInitialBlackScreenType()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		Nullable result = null;
		foreach (IVisualNovelPerformanceBase startPerformance in StartPerformances)
		{
			if (startPerformance is IVisualNovelPerformanceLeaveBlackScreen)
			{
				return null;
			}
			IVisualNovelPerformanceEnterBlackScreen val = (IVisualNovelPerformanceEnterBlackScreen)(object)((startPerformance is IVisualNovelPerformanceEnterBlackScreen) ? startPerformance : null);
			if (val == null)
			{
				continue;
			}
			float? startTime = ((IVisualNovelPerformanceBase)val).StartTime;
			if (!startTime.HasValue || !(startTime.GetValueOrDefault() > 0f))
			{
				EVisualNovelBlackScreenType valueOrDefault = val.ScreenType.GetValueOrDefault();
				if (result.HasValue && result.Value != valueOrDefault)
				{
					return null;
				}
				result = valueOrDefault;
			}
		}
		return result;
	}

	private void ApplyTextConfig(float? dialogueDelay, bool? clickShowFull, Nullable optionInteractionType, int? plotKeyId, IVisualNovelCgBase? cgConfig, IReadOnlyList<IVisualNovelPerformanceBase>? startPerformances, IReadOnlyList<IVisualNovelPerformanceBase>? endPerformances)
	{
		DialogueDelay = dialogueDelay.GetValueOrDefault();
		ClickShowFull = clickShowFull == true;
		OptionInteractionType = optionInteractionType;
		PlotKeyId = plotKeyId;
		CgConfig = cgConfig;
		StartPerformances = startPerformances ?? Array.Empty<IVisualNovelPerformanceBase>();
		EndPerformances = endPerformances ?? Array.Empty<IVisualNovelPerformanceBase>();
	}

	private void AddCharacterStartPerformance(IVisualNovelPortraitTransform? transform, IVisualNovelRoleConfig? roleConfig)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (SpeakerId != 0 && (transform != null || roleConfig != null))
		{
			IVisualNovelPerformanceModifyRole item = new IVisualNovelPerformanceModifyRole
			{
				Type = (EVisualNovelPerformanceType)3,
				StartTime = 0f,
				WhoId = SpeakerId,
				Transform = transform,
				RoleConfig = roleConfig
			};
			List<IVisualNovelPerformanceBase> list = new List<IVisualNovelPerformanceBase>(StartPerformances.Count + 1) { (IVisualNovelPerformanceBase)(object)item };
			list.AddRange(StartPerformances);
			StartPerformances = list;
		}
	}

	private static IReadOnlyList<VisualNovelOption> CreateOptions(IReadOnlyList<DialogueOption> options)
	{
		if (options.Count == 0)
		{
			return Array.Empty<VisualNovelOption>();
		}
		List<VisualNovelOption> list = new List<VisualNovelOption>(options.Count);
		foreach (DialogueOption option in options)
		{
			list.Add(VisualNovelOption.Create(option));
		}
		return list;
	}
}
