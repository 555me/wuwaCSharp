using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBaseInfoComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TidName
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsShowNameOnHead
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

	public IEntityCategory? Category
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityCategory).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityScanFunction? ScanFunction
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityScanFunction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HeadInfo
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ECamp Camp
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ECamp.Player;
			}
			return (ECamp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAoiLayer AoiLayer
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EAoiLayer.Default;
			}
			return (EAoiLayer)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAoizRadius AoiZRadius
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return EAoizRadius.Default;
			}
			return (EAoizRadius)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string AoiGroupKey
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsAoiFitterPlatform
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

	public ICustomAoizRadius? CustomAoiZRadius
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(ICustomAoizRadius).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MapIcon
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PackId
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Occupation
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IHeadStateViewConfig? HeadStateViewConfig
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IHeadStateViewConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EntityPropertyId
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FocusPriority
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EOnlineInteractType OnlineInteractType
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return EOnlineInteractType.HostOnly;
			}
			return (EOnlineInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NotAllowHidedByTargetRange
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ENpcDensity LowerNpcDensity
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return ENpcDensity.Middle;
			}
			return (ENpcDensity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DataLayersLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ChildEntityIdsLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsOnlineStandalone
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SpecifiedOnlineStandaloneParentUidsLength
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EEntityUpdateStrategy EntityUpdateStrategy
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return EEntityUpdateStrategy.Custom;
			}
			return (EEntityUpdateStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EMaterialUpdateStrategy MaterialUpdateStrategy
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return EMaterialUpdateStrategy.Custom;
			}
			return (EMaterialUpdateStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETimeScaleModifyStrategy TimeScaleModifyStrategy
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return ETimeScaleModifyStrategy.Default;
			}
			return (ETimeScaleModifyStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEntityGravityConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityGravityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HeadInfoChangeConfigLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsForceDestroy
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ITimeScaleConfig? TimeScaleConfig
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeScaleConfig).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public int EntityAttachPointListLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DelayDestroyDistance
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EClientEntityMark IsClientEntityFlag
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return EClientEntityMark.ServerEntity;
			}
			return (EClientEntityMark)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepAnimationRateWithShadow
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBaseInfoComponent GetRootAsIBaseInfoComponent(ByteBuffer _bb)
	{
		return GetRootAsIBaseInfoComponent(_bb, default);
	}

	public static IBaseInfoComponent GetRootAsIBaseInfoComponent(ByteBuffer _bb, IBaseInfoComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseInfoComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetAoiGroupKeyBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetAoiGroupKeyArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public Span<byte> GetOccupationBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetOccupationArray()
	{
		return __p.__vector_as_array<byte>(32);
	}

	public int DataLayers(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDataLayersBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetDataLayersArray()
	{
		return __p.__vector_as_array<int>(46);
	}

	public int ChildEntityIds(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetChildEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetChildEntityIdsArray()
	{
		return __p.__vector_as_array<int>(48);
	}

	public string SpecifiedOnlineStandaloneParentUids(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public IHeadInfoChangeData? HeadInfoChangeConfig(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return default(IHeadInfoChangeData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IEntityAttachPoint? EntityAttachPointList(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityAttachPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IBaseInfoComponent> CreateIBaseInfoComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset TidNameOffset = default(StringOffset), bool IsShowNameOnHead = false, Offset<IEntityCategory> CategoryOffset = default(Offset<IEntityCategory>), Offset<IEntityScanFunction> ScanFunctionOffset = default(Offset<IEntityScanFunction>), int HeadInfo = 0, ECamp Camp = ECamp.Player, EAoiLayer AoiLayer = EAoiLayer.Default, EAoizRadius AoiZRadius = EAoizRadius.Default, StringOffset AoiGroupKeyOffset = default(StringOffset), bool IsAoiFitterPlatform = false, Offset<ICustomAoizRadius> CustomAoiZRadiusOffset = default(Offset<ICustomAoizRadius>), int MapIcon = 0, int PackId = 0, StringOffset OccupationOffset = default(StringOffset), Offset<IHeadStateViewConfig> HeadStateViewConfigOffset = default(Offset<IHeadStateViewConfig>), int EntityPropertyId = 0, int FocusPriority = 0, EOnlineInteractType OnlineInteractType = EOnlineInteractType.HostOnly, bool NotAllowHidedByTargetRange = false, ENpcDensity LowerNpcDensity = ENpcDensity.Middle, VectorOffset DataLayersOffset = default(VectorOffset), VectorOffset ChildEntityIdsOffset = default(VectorOffset), bool IsOnlineStandalone = false, VectorOffset SpecifiedOnlineStandaloneParentUidsOffset = default(VectorOffset), Offset<IFixProcessor> FixProcessorOffset = default(Offset<IFixProcessor>), EEntityUpdateStrategy EntityUpdateStrategy = EEntityUpdateStrategy.Custom, EMaterialUpdateStrategy MaterialUpdateStrategy = EMaterialUpdateStrategy.Custom, ETimeScaleModifyStrategy TimeScaleModifyStrategy = ETimeScaleModifyStrategy.Default, Offset<IEntityGravityConfig> GravityConfigOffset = default(Offset<IEntityGravityConfig>), VectorOffset HeadInfoChangeConfigOffset = default(VectorOffset), bool IsForceDestroy = false, ITimeScaleConfigT TimeScaleConfig = null, VectorOffset EntityAttachPointListOffset = default(VectorOffset), int DelayDestroyDistance = 0, EClientEntityMark IsClientEntityFlag = EClientEntityMark.ServerEntity, bool KeepAnimationRateWithShadow = false, uint NullMask = 0u)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(38);
		AddNullMask(builder, NullMask);
		AddDelayDestroyDistance(builder, DelayDestroyDistance);
		AddEntityAttachPointList(builder, EntityAttachPointListOffset);
		AddTimeScaleConfig(builder, ITimeScaleConfig.Pack(builder, TimeScaleConfig));
		AddHeadInfoChangeConfig(builder, HeadInfoChangeConfigOffset);
		AddGravityConfig(builder, GravityConfigOffset);
		AddFixProcessor(builder, FixProcessorOffset);
		AddSpecifiedOnlineStandaloneParentUids(builder, SpecifiedOnlineStandaloneParentUidsOffset);
		AddChildEntityIds(builder, ChildEntityIdsOffset);
		AddDataLayers(builder, DataLayersOffset);
		AddFocusPriority(builder, FocusPriority);
		AddEntityPropertyId(builder, EntityPropertyId);
		AddHeadStateViewConfig(builder, HeadStateViewConfigOffset);
		AddOccupation(builder, OccupationOffset);
		AddPackId(builder, PackId);
		AddMapIcon(builder, MapIcon);
		AddCustomAoiZRadius(builder, CustomAoiZRadiusOffset);
		AddAoiGroupKey(builder, AoiGroupKeyOffset);
		AddHeadInfo(builder, HeadInfo);
		AddScanFunction(builder, ScanFunctionOffset);
		AddCategory(builder, CategoryOffset);
		AddTidName(builder, TidNameOffset);
		AddKeepAnimationRateWithShadow(builder, KeepAnimationRateWithShadow);
		AddIsClientEntityFlag(builder, IsClientEntityFlag);
		AddIsForceDestroy(builder, IsForceDestroy);
		AddTimeScaleModifyStrategy(builder, TimeScaleModifyStrategy);
		AddMaterialUpdateStrategy(builder, MaterialUpdateStrategy);
		AddEntityUpdateStrategy(builder, EntityUpdateStrategy);
		AddIsOnlineStandalone(builder, IsOnlineStandalone);
		AddLowerNpcDensity(builder, LowerNpcDensity);
		AddNotAllowHidedByTargetRange(builder, NotAllowHidedByTargetRange);
		AddOnlineInteractType(builder, OnlineInteractType);
		AddIsAoiFitterPlatform(builder, IsAoiFitterPlatform);
		AddAoiZRadius(builder, AoiZRadius);
		AddAoiLayer(builder, AoiLayer);
		AddCamp(builder, Camp);
		AddIsShowNameOnHead(builder, IsShowNameOnHead);
		AddDisabled(builder, Disabled);
		return EndIBaseInfoComponent(builder);
	}

	public static void StartIBaseInfoComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(38);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTidName(FlatBufferBuilder builder, StringOffset tidNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidNameOffset.Value, 0);
	}

	public static void AddIsShowNameOnHead(FlatBufferBuilder builder, bool isShowNameOnHead)
	{
		builder.AddBool(2, isShowNameOnHead, false);
	}

	public static void AddCategory(FlatBufferBuilder builder, Offset<IEntityCategory> categoryOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, categoryOffset.Value, 0);
	}

	public static void AddScanFunction(FlatBufferBuilder builder, Offset<IEntityScanFunction> scanFunctionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, scanFunctionOffset.Value, 0);
	}

	public static void AddHeadInfo(FlatBufferBuilder builder, int headInfo)
	{
		builder.AddInt(5, headInfo, 0);
	}

	public static void AddCamp(FlatBufferBuilder builder, ECamp camp)
	{
		builder.AddByte(6, (byte)camp, (byte)0);
	}

	public static void AddAoiLayer(FlatBufferBuilder builder, EAoiLayer aoiLayer)
	{
		builder.AddByte(7, (byte)aoiLayer, (byte)0);
	}

	public static void AddAoiZRadius(FlatBufferBuilder builder, EAoizRadius aoiZRadius)
	{
		builder.AddByte(8, (byte)aoiZRadius, (byte)0);
	}

	public static void AddAoiGroupKey(FlatBufferBuilder builder, StringOffset aoiGroupKeyOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, aoiGroupKeyOffset.Value, 0);
	}

	public static void AddIsAoiFitterPlatform(FlatBufferBuilder builder, bool isAoiFitterPlatform)
	{
		builder.AddBool(10, isAoiFitterPlatform, false);
	}

	public static void AddCustomAoiZRadius(FlatBufferBuilder builder, Offset<ICustomAoizRadius> customAoiZRadiusOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, customAoiZRadiusOffset.Value, 0);
	}

	public static void AddMapIcon(FlatBufferBuilder builder, int mapIcon)
	{
		builder.AddInt(12, mapIcon, 0);
	}

	public static void AddPackId(FlatBufferBuilder builder, int packId)
	{
		builder.AddInt(13, packId, 0);
	}

	public static void AddOccupation(FlatBufferBuilder builder, StringOffset occupationOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, occupationOffset.Value, 0);
	}

	public static void AddHeadStateViewConfig(FlatBufferBuilder builder, Offset<IHeadStateViewConfig> headStateViewConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, headStateViewConfigOffset.Value, 0);
	}

	public static void AddEntityPropertyId(FlatBufferBuilder builder, int entityPropertyId)
	{
		builder.AddInt(16, entityPropertyId, 0);
	}

	public static void AddFocusPriority(FlatBufferBuilder builder, int focusPriority)
	{
		builder.AddInt(17, focusPriority, 0);
	}

	public static void AddOnlineInteractType(FlatBufferBuilder builder, EOnlineInteractType onlineInteractType)
	{
		builder.AddByte(18, (byte)onlineInteractType, (byte)0);
	}

	public static void AddNotAllowHidedByTargetRange(FlatBufferBuilder builder, bool notAllowHidedByTargetRange)
	{
		builder.AddBool(19, notAllowHidedByTargetRange, false);
	}

	public static void AddLowerNpcDensity(FlatBufferBuilder builder, ENpcDensity lowerNpcDensity)
	{
		builder.AddByte(20, (byte)lowerNpcDensity, (byte)0);
	}

	public static void AddDataLayers(FlatBufferBuilder builder, VectorOffset dataLayersOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, dataLayersOffset.Value, 0);
	}

	public static VectorOffset CreateDataLayersVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDataLayersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddChildEntityIds(FlatBufferBuilder builder, VectorOffset childEntityIdsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, childEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateChildEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsOnlineStandalone(FlatBufferBuilder builder, bool isOnlineStandalone)
	{
		builder.AddBool(23, isOnlineStandalone, false);
	}

	public static void AddSpecifiedOnlineStandaloneParentUids(FlatBufferBuilder builder, VectorOffset specifiedOnlineStandaloneParentUidsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(24, specifiedOnlineStandaloneParentUidsOffset.Value, 0);
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpecifiedOnlineStandaloneParentUidsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFixProcessor(FlatBufferBuilder builder, Offset<IFixProcessor> fixProcessorOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, fixProcessorOffset.Value, 0);
	}

	public static void AddEntityUpdateStrategy(FlatBufferBuilder builder, EEntityUpdateStrategy entityUpdateStrategy)
	{
		builder.AddByte(26, (byte)entityUpdateStrategy, (byte)0);
	}

	public static void AddMaterialUpdateStrategy(FlatBufferBuilder builder, EMaterialUpdateStrategy materialUpdateStrategy)
	{
		builder.AddByte(27, (byte)materialUpdateStrategy, (byte)0);
	}

	public static void AddTimeScaleModifyStrategy(FlatBufferBuilder builder, ETimeScaleModifyStrategy timeScaleModifyStrategy)
	{
		builder.AddByte(28, (byte)timeScaleModifyStrategy, (byte)0);
	}

	public static void AddGravityConfig(FlatBufferBuilder builder, Offset<IEntityGravityConfig> gravityConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(29, gravityConfigOffset.Value, 0);
	}

	public static void AddHeadInfoChangeConfig(FlatBufferBuilder builder, VectorOffset headInfoChangeConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, headInfoChangeConfigOffset.Value, 0);
	}

	public static VectorOffset CreateHeadInfoChangeConfigVector(FlatBufferBuilder builder, Offset<IHeadInfoChangeData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHeadInfoChangeConfigVectorBlock(FlatBufferBuilder builder, Offset<IHeadInfoChangeData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IHeadInfoChangeData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHeadInfoChangeConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IHeadInfoChangeData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IHeadInfoChangeData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHeadInfoChangeConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IHeadInfoChangeData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHeadInfoChangeConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIsForceDestroy(FlatBufferBuilder builder, bool isForceDestroy)
	{
		builder.AddBool(31, isForceDestroy, false);
	}

	public static void AddTimeScaleConfig(FlatBufferBuilder builder, Offset<ITimeScaleConfig> timeScaleConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(32, timeScaleConfigOffset.Value, 0);
	}

	public static void AddEntityAttachPointList(FlatBufferBuilder builder, VectorOffset entityAttachPointListOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, entityAttachPointListOffset.Value, 0);
	}

	public static VectorOffset CreateEntityAttachPointListVector(FlatBufferBuilder builder, Offset<IEntityAttachPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityAttachPointListVectorBlock(FlatBufferBuilder builder, Offset<IEntityAttachPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityAttachPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityAttachPointListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityAttachPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityAttachPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityAttachPointListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityAttachPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityAttachPointListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDelayDestroyDistance(FlatBufferBuilder builder, int delayDestroyDistance)
	{
		builder.AddInt(34, delayDestroyDistance, 0);
	}

	public static void AddIsClientEntityFlag(FlatBufferBuilder builder, EClientEntityMark isClientEntityFlag)
	{
		builder.AddByte(35, (byte)isClientEntityFlag, (byte)0);
	}

	public static void AddKeepAnimationRateWithShadow(FlatBufferBuilder builder, bool keepAnimationRateWithShadow)
	{
		builder.AddBool(36, keepAnimationRateWithShadow, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, uint nullMask)
	{
		builder.AddUint(37, nullMask, 0u);
	}

	public static Offset<IBaseInfoComponent> EndIBaseInfoComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBaseInfoComponent>(builder.EndTable());
	}

	public IBaseInfoComponentT UnPack()
	{
		IBaseInfoComponentT baseInfoComponentT = new IBaseInfoComponentT();
		UnPackTo(baseInfoComponentT);
		return baseInfoComponentT;
	}

	public void UnPackTo(IBaseInfoComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TidName = TidName;
		_o.IsShowNameOnHead = IsShowNameOnHead;
		_o.Category = (Category.HasValue ? Category.Value.UnPack() : null);
		_o.ScanFunction = (ScanFunction.HasValue ? ScanFunction.Value.UnPack() : null);
		_o.HeadInfo = HeadInfo;
		_o.Camp = Camp;
		_o.AoiLayer = AoiLayer;
		_o.AoiZRadius = AoiZRadius;
		_o.AoiGroupKey = AoiGroupKey;
		_o.IsAoiFitterPlatform = IsAoiFitterPlatform;
		_o.CustomAoiZRadius = (CustomAoiZRadius.HasValue ? CustomAoiZRadius.Value.UnPack() : null);
		_o.MapIcon = MapIcon;
		_o.PackId = PackId;
		_o.Occupation = Occupation;
		_o.HeadStateViewConfig = (HeadStateViewConfig.HasValue ? HeadStateViewConfig.Value.UnPack() : null);
		_o.EntityPropertyId = EntityPropertyId;
		_o.FocusPriority = FocusPriority;
		_o.OnlineInteractType = OnlineInteractType;
		_o.NotAllowHidedByTargetRange = NotAllowHidedByTargetRange;
		_o.LowerNpcDensity = LowerNpcDensity;
		_o.DataLayers = new List<int>();
		for (int i = 0; i < DataLayersLength; i++)
		{
			_o.DataLayers.Add(DataLayers(i));
		}
		_o.ChildEntityIds = new List<int>();
		for (int j = 0; j < ChildEntityIdsLength; j++)
		{
			_o.ChildEntityIds.Add(ChildEntityIds(j));
		}
		_o.IsOnlineStandalone = IsOnlineStandalone;
		_o.SpecifiedOnlineStandaloneParentUids = new List<string>();
		for (int k = 0; k < SpecifiedOnlineStandaloneParentUidsLength; k++)
		{
			_o.SpecifiedOnlineStandaloneParentUids.Add(SpecifiedOnlineStandaloneParentUids(k));
		}
		_o.FixProcessor = (FixProcessor.HasValue ? FixProcessor.Value.UnPack() : null);
		_o.EntityUpdateStrategy = EntityUpdateStrategy;
		_o.MaterialUpdateStrategy = MaterialUpdateStrategy;
		_o.TimeScaleModifyStrategy = TimeScaleModifyStrategy;
		_o.GravityConfig = (GravityConfig.HasValue ? GravityConfig.Value.UnPack() : null);
		_o.HeadInfoChangeConfig = new List<IHeadInfoChangeDataT>();
		for (int l = 0; l < HeadInfoChangeConfigLength; l++)
		{
			_o.HeadInfoChangeConfig.Add(HeadInfoChangeConfig(l).HasValue ? HeadInfoChangeConfig(l).Value.UnPack() : null);
		}
		_o.IsForceDestroy = IsForceDestroy;
		_o.TimeScaleConfig = (TimeScaleConfig.HasValue ? TimeScaleConfig.Value.UnPack() : null);
		_o.EntityAttachPointList = new List<IEntityAttachPointT>();
		for (int m = 0; m < EntityAttachPointListLength; m++)
		{
			_o.EntityAttachPointList.Add(EntityAttachPointList(m).HasValue ? EntityAttachPointList(m).Value.UnPack() : null);
		}
		_o.DelayDestroyDistance = DelayDestroyDistance;
		_o.IsClientEntityFlag = IsClientEntityFlag;
		_o.KeepAnimationRateWithShadow = KeepAnimationRateWithShadow;
		_o.NullMask = NullMask;
	}

	public static Offset<IBaseInfoComponent> Pack(FlatBufferBuilder builder, IBaseInfoComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidNameOffset = ((_o.TidName == null) ? default(StringOffset) : builder.CreateString(_o.TidName));
		Offset<IEntityCategory> categoryOffset = ((_o.Category == null) ? default(Offset<IEntityCategory>) : IEntityCategory.Pack(builder, _o.Category));
		Offset<IEntityScanFunction> scanFunctionOffset = ((_o.ScanFunction == null) ? default(Offset<IEntityScanFunction>) : IEntityScanFunction.Pack(builder, _o.ScanFunction));
		StringOffset aoiGroupKeyOffset = ((_o.AoiGroupKey == null) ? default(StringOffset) : builder.CreateString(_o.AoiGroupKey));
		Offset<ICustomAoizRadius> customAoiZRadiusOffset = ((_o.CustomAoiZRadius == null) ? default(Offset<ICustomAoizRadius>) : ICustomAoizRadius.Pack(builder, _o.CustomAoiZRadius));
		StringOffset occupationOffset = ((_o.Occupation == null) ? default(StringOffset) : builder.CreateString(_o.Occupation));
		Offset<IHeadStateViewConfig> headStateViewConfigOffset = ((_o.HeadStateViewConfig == null) ? default(Offset<IHeadStateViewConfig>) : IHeadStateViewConfig.Pack(builder, _o.HeadStateViewConfig));
		VectorOffset dataLayersOffset = default;
		if (_o.DataLayers != null)
		{
			int[] data = _o.DataLayers.ToArray();
			dataLayersOffset = CreateDataLayersVector(builder, data);
		}
		VectorOffset childEntityIdsOffset = default;
		if (_o.ChildEntityIds != null)
		{
			int[] data2 = _o.ChildEntityIds.ToArray();
			childEntityIdsOffset = CreateChildEntityIdsVector(builder, data2);
		}
		VectorOffset specifiedOnlineStandaloneParentUidsOffset = default;
		if (_o.SpecifiedOnlineStandaloneParentUids != null)
		{
			StringOffset[] array = new StringOffset[_o.SpecifiedOnlineStandaloneParentUids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.SpecifiedOnlineStandaloneParentUids[i]);
			}
			specifiedOnlineStandaloneParentUidsOffset = CreateSpecifiedOnlineStandaloneParentUidsVector(builder, array);
		}
		Offset<IFixProcessor> fixProcessorOffset = ((_o.FixProcessor == null) ? default(Offset<IFixProcessor>) : IFixProcessor.Pack(builder, _o.FixProcessor));
		Offset<IEntityGravityConfig> gravityConfigOffset = ((_o.GravityConfig == null) ? default(Offset<IEntityGravityConfig>) : IEntityGravityConfig.Pack(builder, _o.GravityConfig));
		VectorOffset headInfoChangeConfigOffset = default;
		if (_o.HeadInfoChangeConfig != null)
		{
			Offset<IHeadInfoChangeData>[] array2 = new Offset<IHeadInfoChangeData>[_o.HeadInfoChangeConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IHeadInfoChangeData.Pack(builder, _o.HeadInfoChangeConfig[j]);
			}
			headInfoChangeConfigOffset = CreateHeadInfoChangeConfigVector(builder, array2);
		}
		VectorOffset entityAttachPointListOffset = default;
		if (_o.EntityAttachPointList != null)
		{
			Offset<IEntityAttachPoint>[] array3 = new Offset<IEntityAttachPoint>[_o.EntityAttachPointList.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IEntityAttachPoint.Pack(builder, _o.EntityAttachPointList[k]);
			}
			entityAttachPointListOffset = CreateEntityAttachPointListVector(builder, array3);
		}
		return CreateIBaseInfoComponent(builder, _o.Disabled, tidNameOffset, _o.IsShowNameOnHead, categoryOffset, scanFunctionOffset, _o.HeadInfo, _o.Camp, _o.AoiLayer, _o.AoiZRadius, aoiGroupKeyOffset, _o.IsAoiFitterPlatform, customAoiZRadiusOffset, _o.MapIcon, _o.PackId, occupationOffset, headStateViewConfigOffset, _o.EntityPropertyId, _o.FocusPriority, _o.OnlineInteractType, _o.NotAllowHidedByTargetRange, _o.LowerNpcDensity, dataLayersOffset, childEntityIdsOffset, _o.IsOnlineStandalone, specifiedOnlineStandaloneParentUidsOffset, fixProcessorOffset, _o.EntityUpdateStrategy, _o.MaterialUpdateStrategy, _o.TimeScaleModifyStrategy, gravityConfigOffset, headInfoChangeConfigOffset, _o.IsForceDestroy, _o.TimeScaleConfig, entityAttachPointListOffset, _o.DelayDestroyDistance, _o.IsClientEntityFlag, _o.KeepAnimationRateWithShadow, _o.NullMask);
	}
}
