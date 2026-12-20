using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using Google.FlatBuffers;
using UnrealEngine;

namespace CSharpScript.Game.Module.Inventory;

public class ItemConfig
{
	public int Id;

	public InventoryDefine.EItemDataType ItemDataType;

	public InventoryDefine.EItemType? ItemType;

	public InventoryDefine.EItemMainTypeId MainTypeId = InventoryDefine.EItemMainTypeId.Common;

	public string Name = "";

	public string? TypeDescription;

	public string AttributesDescription = "";

	public string[] AttributesDescriptionArgs = Array.Empty<string>();

	public string ObtainedShowDescription = "";

	public string? BgDescription;

	public bool ShowInBag;

	public string Icon = "";

	public string? IconBig;

	public string? IconMiddle;

	public string? IconSmall;

	public string? IconSprite;

	public string? Mesh;

	public int QualityId;

	public int[]? ItemAccess = Array.Empty<int>();

	public int SortIndex;

	public InventoryDefine.ERedDotDisableRule RedDotDisableRule;

	public Dictionary<int, int> Parameters = new Dictionary<int, int>();

	public Dictionary<int, int> ExpiredConvertItemMap = new Dictionary<int, int>();

	public int ItemBuffType;

	public int[] ShowTypes = Array.Empty<int>();

	public ESkipName PreviewType = ESkipName.NoSkip;

	public bool ShowPreview;

	public void Refresh(IFlatbufferObject config, InventoryDefine.EItemDataType type, int itemId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Unknown result type (might be due to invalid IL or missing references)
		Id = itemId;
		if (!(config is ItemInfo val))
		{
			if (!(config is PhantomItem config2))
			{
				if (!(config is WeaponConf config3))
				{
					if (!(config is RoleInfo config4))
					{
						if (!(config is BackgroundCard config5))
						{
							if (!(config is PreviewItem config6))
							{
								if (!(config is RogueCurrency config7))
								{
									if (!(config is RogueResCurrency config8))
									{
										if (!(config is RoleSkin config9))
										{
											if (!(config is WeaponSkin config10))
											{
												if (!(config is FlySkinConfig config11))
												{
													if (!(config is PlayerHeadRe config12))
													{
														if (!(config is AbyssItem config13))
														{
															if (!(config is PhantomBattleCard config14))
															{
																if (!(config is PhantomBattleBadge config15))
																{
																	if (!(config is HonamiStoryItem config16))
																	{
																		if (!(config is HonamiStoryWeapon config17))
																		{
																			if (!(config is CalabashSkin config18))
																			{
																				if (!(config is MotorFrame config19))
																				{
																					if (!(config is MotorSticker config20))
																					{
																						if (!(config is MotorDecorations config21))
																						{
																							if (!(config is MotorSkin config22))
																							{
																								if (!(config is ChatDialog config23))
																								{
																									if (!(config is ChatBg config24))
																									{
																										if (!(config is ChatTheme config25))
																										{
																											if (!(config is ChatCharm config26))
																											{
																												if (!(config is Furniture config27))
																												{
																													if (!(config is PinballRoleConfig config28))
																													{
																														if (!(config is PinballWeaponConfig config29))
																														{
																															if (!(config is DangoBrawlRole config30))
																															{
																																if (!(config is Ornament config31))
																																{
																																	if (!(config is RoverRogueCurrency config32))
																																	{
																																		if (!(config is MechaModel config33))
																																		{
																																			if (!(config is MechaPart config34))
																																			{
																																				if (!(config is MechaDyeColor config35))
																																				{
																																					if (!(config is MechaChroma config36))
																																					{
																																						if (!(config is DiceGameDice config37))
																																						{
																																							if (!(config is DiceGameBadge config38))
																																							{
																																								if (config is DiceGameCoreBadge config39)
																																								{
																																									RefreshDiceGameCoreBadgeConfig(config39);
																																								}
																																							}
																																							else
																																							{
																																								RefreshDiceGameBadgeConfig(config38);
																																							}
																																						}
																																						else
																																						{
																																							RefreshDiceGameDiceConfig(config37);
																																						}
																																					}
																																					else
																																					{
																																						Icon = config36.Icon;
																																						QualityId = config36.QualityId;
																																						AttributesDescription = config36.AttributesDescription;
																																						RefreshMechaChromaConfig(config36);
																																					}
																																				}
																																				else
																																				{
																																					Icon = config35.Icon;
																																					QualityId = config35.QualityId;
																																					AttributesDescription = config35.AttributesDescription;
																																					RefreshMechaDyeColorConfig(config35);
																																				}
																																			}
																																			else
																																			{
																																				Icon = config34.Icon;
																																				QualityId = config34.QualityId;
																																				AttributesDescription = config34.AttributesDescription;
																																				RefreshMechaPartConfig(config34);
																																			}
																																		}
																																		else
																																		{
																																			Icon = config33.Icon;
																																			QualityId = config33.QualityId;
																																			AttributesDescription = config33.AttributesDescription;
																																			RefreshMechaModelConfig(config33);
																																		}
																																	}
																																	else
																																	{
																																		Icon = config32.Icon;
																																		QualityId = config32.QualityId;
																																		AttributesDescription = config32.AttributesDescription;
																																		RefreshRoverRogueCurrency(config32);
																																	}
																																}
																																else
																																{
																																	Icon = config31.Icon;
																																	QualityId = config31.QualityId;
																																	AttributesDescription = config31.AttributesDescription;
																																	RefreshOrnamentConfig(config31);
																																}
																															}
																															else
																															{
																																Icon = config30.Icon;
																																QualityId = config30.QualityId;
																																AttributesDescription = config30.AttributesDescription;
																																RefreshDangoBrawlRoleConfig(config30);
																															}
																														}
																														else
																														{
																															Icon = config29.Icon;
																															QualityId = config29.QualityId;
																															AttributesDescription = config29.AttributesDescription;
																															RefreshPinballWeaponConfig(config29);
																														}
																													}
																													else
																													{
																														Icon = config28.Icon;
																														QualityId = config28.QualityId;
																														AttributesDescription = config28.AttributesDescription;
																														RefreshPinballRoleConfig(config28);
																													}
																												}
																												else
																												{
																													Icon = config27.Icon;
																													QualityId = config27.QualityId;
																													AttributesDescription = config27.AttributesDescription;
																													RefreshFurnitureConfig(config27);
																												}
																											}
																											else
																											{
																												Icon = config26.Icon;
																												QualityId = config26.QualityId;
																												AttributesDescription = config26.AttributesDescription;
																												RefreshPhoneChatCharmConfig(config26);
																											}
																										}
																										else
																										{
																											Icon = config25.Icon;
																											QualityId = config25.QualityId;
																											AttributesDescription = config25.AttributesDescription;
																											RefreshPhoneChatThemeConfig(config25);
																										}
																									}
																									else
																									{
																										Icon = config24.Icon;
																										QualityId = config24.QualityId;
																										AttributesDescription = config24.AttributesDescription;
																										RefreshPhoneChatBackGroundConfig(config24);
																									}
																								}
																								else
																								{
																									Icon = config23.Icon;
																									QualityId = config23.QualityId;
																									AttributesDescription = config23.AttributesDescription;
																									RefreshPhoneChatDialogShowConfig(config23);
																								}
																							}
																							else
																							{
																								Icon = config22.Icon;
																								QualityId = config22.QualityId;
																								AttributesDescription = config22.AttributesDescription;
																								RefreshMotorSkinConfig(config22);
																							}
																						}
																						else
																						{
																							Icon = config21.Icon;
																							QualityId = config21.QualityId;
																							AttributesDescription = config21.AttributesDescription;
																							RefreshMotorDecorationConfig(config21);
																						}
																					}
																					else
																					{
																						Icon = config20.Icon;
																						QualityId = config20.QualityId;
																						AttributesDescription = config20.AttributesDescription;
																						RefreshMotorStickerConfig(config20);
																					}
																				}
																				else
																				{
																					Icon = config19.Icon;
																					QualityId = config19.QualityId;
																					AttributesDescription = config19.AttributesDescription;
																					RefreshMotorFrameConfig(config19);
																				}
																			}
																			else
																			{
																				Icon = config18.Icon;
																				QualityId = config18.QualityId;
																				AttributesDescription = config18.AttributesDescription;
																				RefreshCalabashSkinConfig(config18);
																			}
																		}
																		else
																		{
																			Icon = config17.Icon;
																			QualityId = config17.QualityId;
																			AttributesDescription = config17.AttributesDescription;
																			RefreshHonamiStoryWeaponConfig(config17);
																		}
																	}
																	else
																	{
																		Icon = config16.Icon;
																		QualityId = config16.QualityId;
																		AttributesDescription = config16.AttributesDescription;
																		RefreshHonamiStoryItemConfig(config16);
																	}
																}
																else
																{
																	Icon = config15.Icon;
																	QualityId = config15.QualityId;
																	AttributesDescription = config15.AttributesDescription;
																	RefreshPhantomArenaBadgeConfig(config15);
																}
															}
															else
															{
																Icon = config14.Icon;
																QualityId = config14.QualityId;
																AttributesDescription = config14.AttributesDescription;
																RefreshPhantomArenaCardConfig(config14);
															}
														}
														else
														{
															Icon = config13.Icon;
															QualityId = config13.QualityId;
															AttributesDescription = config13.AttributesDescription;
															RefreshAbyssItemConfig(config13);
														}
													}
													else
													{
														Icon = config12.Icon;
														QualityId = config12.QualityId;
														AttributesDescription = config12.AttributesDescription;
														RefreshPlayerHeadConfig(config12);
													}
												}
												else
												{
													Icon = config11.Icon;
													QualityId = config11.QualityId;
													AttributesDescription = config11.AttributesDescription;
													RefreshFlySkinConfig(config11);
												}
											}
											else
											{
												Icon = config10.Icon;
												QualityId = config10.QualityId;
												AttributesDescription = config10.AttributesDescription;
												RefreshWeaponSkinConfig(config10);
											}
										}
										else
										{
											Icon = config9.Icon;
											QualityId = config9.QualityId;
											AttributesDescription = config9.AttributesDescription;
											RefreshRoleSkinConfig(config9);
										}
									}
									else
									{
										Icon = config8.Icon;
										QualityId = config8.QualityId;
										AttributesDescription = config8.AttributesDescription;
										RefreshRogueResCurrency(config8);
									}
								}
								else
								{
									Icon = config7.Icon;
									QualityId = config7.QualityId;
									AttributesDescription = config7.AttributesDescription;
									RefreshRogueCurrency(config7);
								}
							}
							else
							{
								Icon = config6.Icon;
								QualityId = config6.QualityId;
								AttributesDescription = config6.AttributesDescription;
								RefreshPreviewItem(config6);
							}
						}
						else
						{
							Icon = config5.Icon;
							QualityId = config5.QualityId;
							AttributesDescription = config5.AttributesDescription;
							RefreshCardConfig(config5);
						}
					}
					else
					{
						Icon = config4.Icon;
						QualityId = config4.QualityId;
						AttributesDescription = config4.AttributesDescription;
						RefreshRoleConfig(config4);
					}
				}
				else
				{
					Icon = config3.Icon;
					QualityId = config3.QualityId;
					AttributesDescription = config3.AttributesDescription;
					RefreshWeaponConfig(config3);
				}
			}
			else
			{
				Icon = config2.Icon;
				QualityId = config2.QualityId;
				AttributesDescription = config2.AttributesDescription;
				RefreshPhantomConfig(config2);
			}
		}
		else if (type == InventoryDefine.EItemDataType.InfrastructureItem)
		{
			Icon = val.Icon;
			QualityId = val.QualityId;
			AttributesDescription = val.AttributesDescription;
			RefreshInfrastructureItemConfig(val);
		}
		else
		{
			ItemInfo config40 = val;
			Icon = config40.Icon;
			QualityId = config40.QualityId;
			AttributesDescription = config40.AttributesDescription;
			RefreshItemConfig(config40);
		}
	}

	private void RefreshItemConfig(ItemInfo config)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Invalid comparison between Unknown and I4
		ItemDataType = InventoryDefine.EItemDataType.CommonItem;
		ItemType = (InventoryDefine.EItemType)config.ItemType;
		MainTypeId = (InventoryDefine.EItemMainTypeId)config.MainTypeId;
		Name = config.Name;
		ItemBuffType = config.ItemBuffType;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		int num = config.GetShowTypesBytes()[0];
		if (num != 0)
		{
			Nullable itemShowTypeConfig = InventoryConfig.Instance.GetItemShowTypeConfig(num);
			if (itemShowTypeConfig.HasValue)
			{
				ItemShowType value = itemShowTypeConfig.Value;
				TypeDescription = value.Name;
			}
		}
		else
		{
			TypeDescription = null;
		}
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = config.Mesh;
		ItemAccess = config.GetItemAccessArray();
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		Parameters.Clear();
		int parametersLength = config.ParametersLength;
		for (int i = 0; i < parametersLength; i++)
		{
			Nullable val = config.Parameters(i);
			Dictionary<int, int> parameters = Parameters;
			DicIntInt value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			parameters[key] = value2.Value;
		}
		SortIndex = config.SortIndex;
		ShowTypes = config.GetShowTypesArray();
		ExpiredConvertItemMap = config.ConvertItems();
		Nullable val2 = SpecialItemConfig.Instance?.GetConfig(Id);
		int num2;
		if (!val2.HasValue)
		{
			num2 = 0;
		}
		else
		{
			SpecialItem valueOrDefault = val2.GetValueOrDefault();
			num2 = valueOrDefault.PreviewModelId;
		}
		if (num2 > 0)
		{
			PreviewType = ESkipName.SkipToSummonShowView;
			ShowPreview = true;
		}
		if (Parameters.TryGetValue(2, out var value3))
		{
			Nullable val3 = GiftPackageConfig.Instance?.GetGiftPackageConfig(value3);
			if (val3.HasValue)
			{
				GiftPackage valueOrDefault2 = val3.GetValueOrDefault();
				if ((int)valueOrDefault2.Type == 6)
				{
					PreviewType = ESkipName.SkipToItemRewardSelectPreview;
					ShowPreview = true;
				}
			}
		}
		if (Parameters.TryGetValue(4, out var value4) && SkinConfig.Instance.IsMechaGiftPackage(value4))
		{
			PreviewType = ESkipName.SkipToMechaDiyPreview;
			ShowPreview = true;
		}
	}

	private void RefreshPhantomConfig(PhantomItem config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhantomItem;
		ItemType = InventoryDefine.EItemType.Phantom;
		MainTypeId = InventoryDefine.EItemMainTypeId.Phantom;
		Name = config.MonsterName;
		TypeDescription = config.TypeDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = config.Mesh;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ItemBuffType = 0;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		IconBig = config.IconBig;
	}

	private void RefreshRogueCurrency(RogueCurrency config)
	{
		ItemDataType = InventoryDefine.EItemDataType.RogueCurrency;
		QualityId = config.QualityId;
		ItemType = InventoryDefine.EItemType.RogueCurrency;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ItemBuffType = 0;
		Name = config.Title;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshRogueResCurrency(RogueResCurrency config)
	{
		ItemDataType = InventoryDefine.EItemDataType.RogueResCurrency;
		QualityId = config.QualityId;
		ItemType = InventoryDefine.EItemType.RogueCurrency;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ItemBuffType = 0;
		Name = config.Title;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshWeaponConfig(WeaponConf config)
	{
		ItemDataType = InventoryDefine.EItemDataType.WeaponItem;
		ItemType = InventoryDefine.EItemType.Weapon;
		MainTypeId = InventoryDefine.EItemMainTypeId.Weapon;
		Name = config.WeaponName;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = config.Mesh;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ItemBuffType = 0;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		IconBig = config.IconBig;
	}

	private void RefreshFlySkinConfig(FlySkinConfig config)
	{
		ItemDataType = InventoryDefine.EItemDataType.FlySkinItem;
		QualityId = config.QualityId;
		ItemType = InventoryDefine.EItemType.FlySkin;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = config.Mesh;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshWeaponSkinConfig(WeaponSkin config)
	{
		ItemDataType = InventoryDefine.EItemDataType.WeaponSkinItem;
		ItemType = InventoryDefine.EItemType.WeaponSkin;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconBig = config.IconBig;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = config.Mesh;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshPlayerHeadConfig(PlayerHeadRe config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PlayerHeadItem;
		ItemType = InventoryDefine.EItemType.PlayerHead;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshRoleSkinConfig(RoleSkin config)
	{
		ItemDataType = InventoryDefine.EItemDataType.RoleSkinItem;
		ItemType = InventoryDefine.EItemType.RoleSkin;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshAbyssItemConfig(AbyssItem config)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		ItemDataType = InventoryDefine.EItemDataType.DangoAbyssItem;
		ItemType = InventoryDefine.EItemType.AbyssItem;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = null;
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = true;
		ObtainedShowDescription = "";
		AttributesDescription = config.AttributesDescription;
		Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(config.QualityId);
		object obj;
		if (!abyssQualityById.HasValue)
		{
			obj = null;
		}
		else
		{
			AbyssQuality valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj = valueOrDefault.Mesh;
		}
		if (obj == null)
		{
			obj = "";
		}
		Mesh = (string?)obj;
	}

	private void RefreshRoleConfig(RoleInfo config)
	{
		SModelConfig modelConfig = ModelUtil.GetModelConfig(config.MeshId);
		ItemDataType = InventoryDefine.EItemDataType.RoleItem;
		ItemType = null;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = null;
		BgDescription = null;
		IconMiddle = config.RoleHeadIconBig;
		IconSmall = config.RoleHeadIcon;
		Icon = config.RoleHeadIconLarge;
		Mesh = ((modelConfig != null) ? ((FSoftObjectPtr)modelConfig.网格体).ToAssetPathName() : null);
		ItemAccess = null;
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ItemBuffType = 0;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshCardConfig(BackgroundCard config)
	{
		ItemDataType = InventoryDefine.EItemDataType.CardItem;
		ItemType = InventoryDefine.EItemType.Card;
		MainTypeId = InventoryDefine.EItemMainTypeId.Card;
		Name = config.Title;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = null;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ItemBuffType = 0;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshPreviewItem(PreviewItem config)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ItemDataType = InventoryDefine.EItemDataType.PreviewItem;
		ItemType = InventoryDefine.EItemType.Phantom;
		MainTypeId = InventoryDefine.EItemMainTypeId.Phantom;
		Name = config.Name;
		int num = config.ShowTypes(0);
		if (num != 0)
		{
			Nullable itemShowTypeConfig = InventoryConfig.Instance.GetItemShowTypeConfig(num);
			if (itemShowTypeConfig.HasValue)
			{
				ItemShowType value = itemShowTypeConfig.Value;
				TypeDescription = value.Name;
			}
		}
		else
		{
			TypeDescription = null;
		}
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = null;
		ItemAccess = config.GetPreviewItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ItemBuffType = 0;
		ShowTypes = config.GetShowTypesArray();
		IconBig = config.IconBig;
	}

	private void RefreshPhantomArenaCardConfig(PhantomBattleCard config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhantomArenaCard;
		ItemType = InventoryDefine.EItemType.PhantomArenaCard;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = null;
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = "";
		AttributesDescription = config.AttributesDescription;
	}

	private void RefreshPhantomArenaBadgeConfig(PhantomBattleBadge config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhantomArenaBadge;
		ItemType = InventoryDefine.EItemType.PhantomArenaBadge;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = null;
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = "";
		AttributesDescription = config.AttributesDescription;
	}

	private void RefreshHonamiStoryItemConfig(HonamiStoryItem config)
	{
		ItemDataType = InventoryDefine.EItemDataType.HonamiStoryItem;
		ItemType = InventoryDefine.EItemType.HonamiStoryItem;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = null;
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = true;
		ObtainedShowDescription = "";
		AttributesDescription = config.AttributesDescription;
		Mesh = config.Mesh;
	}

	private void RefreshHonamiStoryWeaponConfig(HonamiStoryWeapon config)
	{
		ItemDataType = InventoryDefine.EItemDataType.HonamiStoryWeapon;
		ItemType = InventoryDefine.EItemType.HonamiStoryWeapon;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		int attributesDescriptionArgsLength = config.AttributesDescriptionArgsLength;
		string[] array = new string[attributesDescriptionArgsLength];
		for (int i = 0; i < attributesDescriptionArgsLength; i++)
		{
			array[i] = config.AttributesDescriptionArgs(i);
		}
		AttributesDescriptionArgs = array;
		TypeDescription = config.TypeDescription;
	}

	private void RefreshCalabashSkinConfig(CalabashSkin config)
	{
		ItemDataType = InventoryDefine.EItemDataType.CalabashSkinItem;
		ItemType = InventoryDefine.EItemType.CalabashSkin;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = null;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = config.SortIndex;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}

	private void RefreshInfrastructureItemConfig(ItemInfo config)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ItemDataType = InventoryDefine.EItemDataType.InfrastructureItem;
		ItemType = InventoryDefine.EItemType.InfrastructureItem;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		int num = config.GetShowTypesBytes()[0];
		if (num != 0)
		{
			Nullable itemShowTypeConfig = InventoryConfig.Instance.GetItemShowTypeConfig(num);
			if (itemShowTypeConfig.HasValue)
			{
				ItemShowType value = itemShowTypeConfig.Value;
				TypeDescription = value.Name;
			}
		}
		else
		{
			TypeDescription = null;
		}
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		Mesh = null;
	}

	private void RefreshMotorFrameConfig(MotorFrame config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MotorFrameItem;
		ItemType = InventoryDefine.EItemType.MotorFrame;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Title;
		TypeDescription = config.TypeDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
		IconBig = config.IconBig;
	}

	private void RefreshMechaModelConfig(MechaModel config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MechaModelItem;
		ItemType = InventoryDefine.EItemType.MechaModel;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
		PreviewType = ESkipName.SkipToMechaDiyPreview;
		ShowPreview = true;
	}

	private void RefreshMechaPartConfig(MechaPart config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MechaPartItem;
		ItemType = InventoryDefine.EItemType.MechaPart;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
		PreviewType = ESkipName.SkipToMechaDiyPreview;
		ShowPreview = true;
	}

	private void RefreshMechaDyeColorConfig(MechaDyeColor config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MechaDyeColorItem;
		ItemType = InventoryDefine.EItemType.MechaDyeColor;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
		PreviewType = ESkipName.SkipToMechaDiyPreview;
		ShowPreview = true;
	}

	private void RefreshMechaChromaConfig(MechaChroma config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MechaChromaItem;
		ItemType = InventoryDefine.EItemType.MechaChroma;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
		PreviewType = ESkipName.SkipToMechaDiyPreview;
		ShowPreview = true;
	}

	private void RefreshDiceGameDiceConfig(DiceGameDice config)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ItemDataType = InventoryDefine.EItemDataType.DiceGameDiceItem;
		ItemType = InventoryDefine.EItemType.DiceGameDice;
		string name = config.Name;
		string diceDetailedIcon = DiceGamePresentationConfig.GetDiceDetailedIcon(config.Id);
		Nullable diceSort = DiceGameConfig.Instance.GetDiceSort(config.Type);
		object typeDescription;
		if (!diceSort.HasValue)
		{
			typeDescription = null;
		}
		else
		{
			DiceGameDiceSort valueOrDefault = diceSort.GetValueOrDefault();
			typeDescription = valueOrDefault.SortName;
		}
		RefreshDiceGameItemCommon(name, diceDetailedIcon, (string?)typeDescription, config.Rarity, config.SortIndex, config.AttributesDescription, config.BgDescription);
	}

	private void RefreshDiceGameBadgeConfig(DiceGameBadge config)
	{
		ItemDataType = InventoryDefine.EItemDataType.DiceGameBadgeItem;
		ItemType = InventoryDefine.EItemType.DiceGameBadge;
		RefreshDiceGameItemCommon(config.Name, DiceGamePresentationConfig.GetBadgeAssemblyIcon(config.Id), "FateDice_Library_DiceCatagory_08", config.Rarity, config.SortIndex, config.AttributesDescription, config.BgDescription);
	}

	private void RefreshDiceGameCoreBadgeConfig(DiceGameCoreBadge config)
	{
		ItemDataType = InventoryDefine.EItemDataType.DiceGameCoreBadgeItem;
		ItemType = InventoryDefine.EItemType.DiceGameCoreBadge;
		RefreshDiceGameItemCommon(config.Name, DiceGamePresentationConfig.GetCoreBadgeItemIcon(config.Id), "FateDice_Library_DiceCatagory_10", config.Rarity, config.SortIndex, config.Desc, config.BgDesc);
	}

	private void RefreshDiceGameItemCommon(string? name, string icon, string? typeDescription, int rarity, int sortIndex, string? attributesDescription, string? bgDescription)
	{
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = name ?? string.Empty;
		Icon = icon;
		IconMiddle = icon;
		IconSmall = icon;
		QualityId = DiceGameConfig.Instance.GetItemQualityId(rarity);
		AttributesDescription = attributesDescription ?? string.Empty;
		BgDescription = bgDescription;
		TypeDescription = typeDescription;
		ItemAccess = null;
		Parameters.Clear();
		SortIndex = sortIndex;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = false;
		ObtainedShowDescription = string.Empty;
		Mesh = null;
	}

	private void RefreshMotorStickerConfig(MotorSticker config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MotorStickerItem;
		ItemType = InventoryDefine.EItemType.MotorSticker;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Title;
		TypeDescription = config.TypeDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
	}

	private void RefreshMotorDecorationConfig(MotorDecorations config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MotorDecorationItem;
		ItemType = InventoryDefine.EItemType.MotorDecoration;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Title;
		TypeDescription = config.TypeDescription;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
	}

	private void RefreshMotorSkinConfig(MotorSkin config)
	{
		ItemDataType = InventoryDefine.EItemDataType.MotorSkinItem;
		ItemType = InventoryDefine.EItemType.MotorSkin;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		Icon = config.Icon;
		IconBig = config.IconBig;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		Mesh = null;
	}

	private void RefreshPhoneChatDialogShowConfig(ChatDialog config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhoneChatDialog;
		ItemType = InventoryDefine.EItemType.PhoneChatDialog;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		PreviewType = ESkipName.SkipToPhoneMsgSetting;
		Name = config.Name;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		TypeDescription = config.TypeDescription;
		AttributesDescription = config.AttributesDescription;
		BgDescription = config.BgDescription;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = true;
		ObtainedShowDescription = "";
		ShowPreview = true;
	}

	private void RefreshPhoneChatBackGroundConfig(ChatBg config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhoneChatBackGround;
		ItemType = InventoryDefine.EItemType.PhoneChatBackGround;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		PreviewType = ESkipName.SkipToPhoneMsgSetting;
		Name = config.Name;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		TypeDescription = config.TypeDescription;
		AttributesDescription = config.AttributesDescription;
		BgDescription = config.BgDescription;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = true;
		ObtainedShowDescription = "";
		ShowPreview = true;
	}

	private void RefreshPhoneChatThemeConfig(ChatTheme config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhoneChatTheme;
		ItemType = InventoryDefine.EItemType.PhoneChatTheme;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		PreviewType = ESkipName.SkipToPhoneMsgSetting;
		Name = config.Name;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		TypeDescription = config.TypeDescription;
		AttributesDescription = config.AttributesDescription;
		BgDescription = config.BgDescription;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = true;
		ObtainedShowDescription = "";
		ShowPreview = true;
	}

	private void RefreshPhoneChatCharmConfig(ChatCharm config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PhoneChatCharm;
		ItemType = InventoryDefine.EItemType.PhoneChatCharm;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		PreviewType = ESkipName.SkipToPhoneMsgSetting;
		Name = config.Name;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		TypeDescription = config.TypeDescription;
		AttributesDescription = config.AttributesDescription;
		BgDescription = config.BgDescription;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ShowInBag = true;
		ObtainedShowDescription = "";
		ShowPreview = true;
	}

	private void RefreshFurnitureConfig(Furniture config)
	{
		ItemDataType = InventoryDefine.EItemDataType.FurnitureItem;
		ItemType = InventoryDefine.EItemType.Furniture;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		Icon = config.Icon;
		IconMiddle = config.IconMiddle;
		IconSmall = config.Icon;
		Mesh = null;
		Parameters.Clear();
		SortIndex = 0;
		ItemBuffType = 0;
		ShowInBag = false;
	}

	private void RefreshPinballRoleConfig(PinballRoleConfig config)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ItemDataType = InventoryDefine.EItemDataType.PinballRoleItem;
		ItemType = InventoryDefine.EItemType.PinballRole;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(config.RoleId);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		Name = (string)obj;
	}

	private void RefreshPinballWeaponConfig(PinballWeaponConfig config)
	{
		ItemDataType = InventoryDefine.EItemDataType.PinballWeaponItem;
		ItemType = InventoryDefine.EItemType.PinballWeapon;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		QualityId = config.QualityId;
	}

	private void RefreshDangoBrawlRoleConfig(DangoBrawlRole config)
	{
		ItemDataType = InventoryDefine.EItemDataType.DangoBrawlRoleItem;
		ItemType = InventoryDefine.EItemType.DangoBrawlRole;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		Name = config.Name;
		QualityId = config.QualityId;
	}

	private void RefreshOrnamentConfig(Ornament config)
	{
		ItemDataType = InventoryDefine.EItemDataType.OrnamentItem;
		ItemType = InventoryDefine.EItemType.Ornament;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		PreviewType = ESkipName.SkipToRoleOrnamentId;
		Name = config.Name;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = (InventoryDefine.ERedDotDisableRule)config.RedDotDisableRule;
		ShowInBag = config.ShowInBag;
		ObtainedShowDescription = config.ObtainedShowDescription;
		ShowPreview = true;
	}

	private void RefreshRoverRogueCurrency(RoverRogueCurrency config)
	{
		ItemDataType = InventoryDefine.EItemDataType.RoverRogueCurrency;
		QualityId = config.QualityId;
		ItemType = InventoryDefine.EItemType.RogueCurrency;
		MainTypeId = InventoryDefine.EItemMainTypeId.Common;
		TypeDescription = config.TypeDescription;
		BgDescription = config.BgDescription;
		IconMiddle = config.IconMiddle;
		IconSmall = config.IconSmall;
		ItemAccess = config.GetItemAccessArray();
		Parameters.Clear();
		SortIndex = 0;
		RedDotDisableRule = InventoryDefine.ERedDotDisableRule.None;
		ItemBuffType = 0;
		Name = config.Title;
		ShowInBag = false;
		ObtainedShowDescription = config.ObtainedShowDescription;
	}
}
