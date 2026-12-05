using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableSectionalUi : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUiOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUiOperationType.Enable;
			}
			return (EUiOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool ShowMiniMap
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowQuestTrack
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowEsc
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowSystem
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowScreenEffect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowRoleFormation
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowRoleStatus
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowBossStatus
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowGuideLayer
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowMonsterHpBar
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowDamageText
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowPing
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowOther
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int AlwaysShowUiSectionsLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool ShowPositionOfficial
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableSectionalUi GetRootAsIEnableSectionalUi(ByteBuffer _bb)
	{
		return GetRootAsIEnableSectionalUi(_bb, default);
	}

	public static IEnableSectionalUi GetRootAsIEnableSectionalUi(ByteBuffer _bb, IEnableSectionalUi obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSectionalUi __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EUiElement AlwaysShowUiSections(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return EUiElement.Guide;
		}
		return (EUiElement)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EUiElement> GetAlwaysShowUiSectionsBytes()
	{
		return __p.__vector_as_span<EUiElement>(32, 1);
	}

	public EUiElement[] GetAlwaysShowUiSectionsArray()
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EUiElement[] array = new EUiElement[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EUiElement)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IEnableSectionalUi> CreateIEnableSectionalUi(FlatBufferBuilder builder, EUiOperationType Type = EUiOperationType.Enable, bool ShowMiniMap = false, bool ShowQuestTrack = false, bool ShowEsc = false, bool ShowSystem = false, bool ShowScreenEffect = false, bool ShowRoleFormation = false, bool ShowRoleStatus = false, bool ShowBossStatus = false, bool ShowGuideLayer = false, bool ShowMonsterHpBar = false, bool ShowDamageText = false, bool ShowPing = false, bool ShowOther = false, VectorOffset AlwaysShowUiSectionsOffset = default(VectorOffset), bool ShowPositionOfficial = false, ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddAlwaysShowUiSections(builder, AlwaysShowUiSectionsOffset);
		AddNullMask(builder, NullMask);
		AddShowPositionOfficial(builder, ShowPositionOfficial);
		AddShowOther(builder, ShowOther);
		AddShowPing(builder, ShowPing);
		AddShowDamageText(builder, ShowDamageText);
		AddShowMonsterHpBar(builder, ShowMonsterHpBar);
		AddShowGuideLayer(builder, ShowGuideLayer);
		AddShowBossStatus(builder, ShowBossStatus);
		AddShowRoleStatus(builder, ShowRoleStatus);
		AddShowRoleFormation(builder, ShowRoleFormation);
		AddShowScreenEffect(builder, ShowScreenEffect);
		AddShowSystem(builder, ShowSystem);
		AddShowEsc(builder, ShowEsc);
		AddShowQuestTrack(builder, ShowQuestTrack);
		AddShowMiniMap(builder, ShowMiniMap);
		AddType(builder, Type);
		return EndIEnableSectionalUi(builder);
	}

	public static void StartIEnableSectionalUi(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddType(FlatBufferBuilder builder, EUiOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowMiniMap(FlatBufferBuilder builder, bool showMiniMap)
	{
		builder.AddBool(1, showMiniMap, false);
	}

	public static void AddShowQuestTrack(FlatBufferBuilder builder, bool showQuestTrack)
	{
		builder.AddBool(2, showQuestTrack, false);
	}

	public static void AddShowEsc(FlatBufferBuilder builder, bool showEsc)
	{
		builder.AddBool(3, showEsc, false);
	}

	public static void AddShowSystem(FlatBufferBuilder builder, bool showSystem)
	{
		builder.AddBool(4, showSystem, false);
	}

	public static void AddShowScreenEffect(FlatBufferBuilder builder, bool showScreenEffect)
	{
		builder.AddBool(5, showScreenEffect, false);
	}

	public static void AddShowRoleFormation(FlatBufferBuilder builder, bool showRoleFormation)
	{
		builder.AddBool(6, showRoleFormation, false);
	}

	public static void AddShowRoleStatus(FlatBufferBuilder builder, bool showRoleStatus)
	{
		builder.AddBool(7, showRoleStatus, false);
	}

	public static void AddShowBossStatus(FlatBufferBuilder builder, bool showBossStatus)
	{
		builder.AddBool(8, showBossStatus, false);
	}

	public static void AddShowGuideLayer(FlatBufferBuilder builder, bool showGuideLayer)
	{
		builder.AddBool(9, showGuideLayer, false);
	}

	public static void AddShowMonsterHpBar(FlatBufferBuilder builder, bool showMonsterHpBar)
	{
		builder.AddBool(10, showMonsterHpBar, false);
	}

	public static void AddShowDamageText(FlatBufferBuilder builder, bool showDamageText)
	{
		builder.AddBool(11, showDamageText, false);
	}

	public static void AddShowPing(FlatBufferBuilder builder, bool showPing)
	{
		builder.AddBool(12, showPing, false);
	}

	public static void AddShowOther(FlatBufferBuilder builder, bool showOther)
	{
		builder.AddBool(13, showOther, false);
	}

	public static void AddAlwaysShowUiSections(FlatBufferBuilder builder, VectorOffset alwaysShowUiSectionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, alwaysShowUiSectionsOffset.Value, 0);
	}

	public static VectorOffset CreateAlwaysShowUiSectionsVector(FlatBufferBuilder builder, EUiElement[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAlwaysShowUiSectionsVectorBlock(FlatBufferBuilder builder, EUiElement[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EUiElement>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAlwaysShowUiSectionsVectorBlock(FlatBufferBuilder builder, ArraySegment<EUiElement> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EUiElement>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAlwaysShowUiSectionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EUiElement>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAlwaysShowUiSectionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddShowPositionOfficial(FlatBufferBuilder builder, bool showPositionOfficial)
	{
		builder.AddBool(15, showPositionOfficial, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(16, nullMask, (ushort)0);
	}

	public static Offset<IEnableSectionalUi> EndIEnableSectionalUi(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSectionalUi>(builder.EndTable());
	}

	public IEnableSectionalUiT UnPack()
	{
		IEnableSectionalUiT enableSectionalUiT = new IEnableSectionalUiT();
		UnPackTo(enableSectionalUiT);
		return enableSectionalUiT;
	}

	public void UnPackTo(IEnableSectionalUiT _o)
	{
		_o.Type = Type;
		_o.ShowMiniMap = ShowMiniMap;
		_o.ShowQuestTrack = ShowQuestTrack;
		_o.ShowEsc = ShowEsc;
		_o.ShowSystem = ShowSystem;
		_o.ShowScreenEffect = ShowScreenEffect;
		_o.ShowRoleFormation = ShowRoleFormation;
		_o.ShowRoleStatus = ShowRoleStatus;
		_o.ShowBossStatus = ShowBossStatus;
		_o.ShowGuideLayer = ShowGuideLayer;
		_o.ShowMonsterHpBar = ShowMonsterHpBar;
		_o.ShowDamageText = ShowDamageText;
		_o.ShowPing = ShowPing;
		_o.ShowOther = ShowOther;
		_o.AlwaysShowUiSections = new List<EUiElement>();
		for (int i = 0; i < AlwaysShowUiSectionsLength; i++)
		{
			_o.AlwaysShowUiSections.Add(AlwaysShowUiSections(i));
		}
		_o.ShowPositionOfficial = ShowPositionOfficial;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableSectionalUi> Pack(FlatBufferBuilder builder, IEnableSectionalUiT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset alwaysShowUiSectionsOffset = default;
		if (_o.AlwaysShowUiSections != null)
		{
			EUiElement[] data = _o.AlwaysShowUiSections.ToArray();
			alwaysShowUiSectionsOffset = CreateAlwaysShowUiSectionsVector(builder, data);
		}
		return CreateIEnableSectionalUi(builder, _o.Type, _o.ShowMiniMap, _o.ShowQuestTrack, _o.ShowEsc, _o.ShowSystem, _o.ShowScreenEffect, _o.ShowRoleFormation, _o.ShowRoleStatus, _o.ShowBossStatus, _o.ShowGuideLayer, _o.ShowMonsterHpBar, _o.ShowDamageText, _o.ShowPing, _o.ShowOther, alwaysShowUiSectionsOffset, _o.ShowPositionOfficial, _o.NullMask);
	}
}
