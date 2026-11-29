using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillInteractComponent : IFlatbufferObject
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

	public string ExploreSkillUiResource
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

	public TExploreSkillInteractOption OptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TExploreSkillInteractOption.NONE;
			}
			return (TExploreSkillInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PlayerStateRestritionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TExploreSkillSearchTargetCfg SearchTargetCfgType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TExploreSkillSearchTargetCfg.NONE;
			}
			return (TExploreSkillSearchTargetCfg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IIgnoresCollisionCfg? IgnoresCollisionCfg
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IIgnoresCollisionCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SelfInteractBlockDetectionKeysLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillInteractComponent GetRootAsIExploreSkillInteractComponent(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillInteractComponent(_bb, default);
	}

	public static IExploreSkillInteractComponent GetRootAsIExploreSkillInteractComponent(ByteBuffer _bb, IExploreSkillInteractComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillInteractComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetExploreSkillUiResourceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetExploreSkillUiResourceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IExploreSkillArrowInteractPoint OptionAsIExploreSkillArrowInteractPoint()
	{
		return this.Option<IExploreSkillArrowInteractPoint>().Value;
	}

	public IExploreSkillCustom OptionAsIExploreSkillCustom()
	{
		return this.Option<IExploreSkillCustom>().Value;
	}

	public IExploreSkillEavesdrop OptionAsIExploreSkillEavesdrop()
	{
		return this.Option<IExploreSkillEavesdrop>().Value;
	}

	public IExploreSkillGraffitiPuzzle OptionAsIExploreSkillGraffitiPuzzle()
	{
		return this.Option<IExploreSkillGraffitiPuzzle>().Value;
	}

	public IExploreSkillLonelyDollPollutant OptionAsIExploreSkillLonelyDollPollutant()
	{
		return this.Option<IExploreSkillLonelyDollPollutant>().Value;
	}

	public IExploreSkillMechascoutDrag OptionAsIExploreSkillMechascoutDrag()
	{
		return this.Option<IExploreSkillMechascoutDrag>().Value;
	}

	public IExploreSkillPullGiant OptionAsIExploreSkillPullGiant()
	{
		return this.Option<IExploreSkillPullGiant>().Value;
	}

	public IExploreSkillPullStatue OptionAsIExploreSkillPullStatue()
	{
		return this.Option<IExploreSkillPullStatue>().Value;
	}

	public IExploreSkillQuantumDiffusion OptionAsIExploreSkillQuantumDiffusion()
	{
		return this.Option<IExploreSkillQuantumDiffusion>().Value;
	}

	public IExploreSkillRagDollCrushingRock OptionAsIExploreSkillRagDollCrushingRock()
	{
		return this.Option<IExploreSkillRagDollCrushingRock>().Value;
	}

	public IExploreSkillRagDollDestroySolidRock OptionAsIExploreSkillRagDollDestroySolidRock()
	{
		return this.Option<IExploreSkillRagDollDestroySolidRock>().Value;
	}

	public IExploreSkillStatueInteractPoint OptionAsIExploreSkillStatueInteractPoint()
	{
		return this.Option<IExploreSkillStatueInteractPoint>().Value;
	}

	public IFollowShooterInteractPoint OptionAsIFollowShooterInteractPoint()
	{
		return this.Option<IFollowShooterInteractPoint>().Value;
	}

	public IFoxJumpInteractPoint OptionAsIFoxJumpInteractPoint()
	{
		return this.Option<IFoxJumpInteractPoint>().Value;
	}

	public IMonsterSummonInteractPoint OptionAsIMonsterSummonInteractPoint()
	{
		return this.Option<IMonsterSummonInteractPoint>().Value;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(14, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? SearchTargetCfg<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAngleWeight SearchTargetCfgAsIAngleWeight()
	{
		return this.SearchTargetCfg<IAngleWeight>().Value;
	}

	public IEnterScreenWeight SearchTargetCfgAsIEnterScreenWeight()
	{
		return this.SearchTargetCfg<IEnterScreenWeight>().Value;
	}

	public string SelfInteractBlockDetectionKeys(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IExploreSkillInteractComponent> CreateIExploreSkillInteractComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset ExploreSkillUiResourceOffset = default(StringOffset), TExploreSkillInteractOption Option_type = TExploreSkillInteractOption.NONE, int OptionOffset = 0, int PlayerStateRestritionId = 0, VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), TExploreSkillSearchTargetCfg SearchTargetCfg_type = TExploreSkillSearchTargetCfg.NONE, int SearchTargetCfgOffset = 0, Offset<IIgnoresCollisionCfg> IgnoresCollisionCfgOffset = default(Offset<IIgnoresCollisionCfg>), VectorOffset SelfInteractBlockDetectionKeysOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddSelfInteractBlockDetectionKeys(builder, SelfInteractBlockDetectionKeysOffset);
		AddIgnoresCollisionCfg(builder, IgnoresCollisionCfgOffset);
		AddSearchTargetCfg(builder, SearchTargetCfgOffset);
		AddCondition(builder, ConditionOffset);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddPlayerStateRestritionId(builder, PlayerStateRestritionId);
		AddOption(builder, OptionOffset);
		AddExploreSkillUiResource(builder, ExploreSkillUiResourceOffset);
		AddNullMask(builder, NullMask);
		AddSearchTargetCfgType(builder, SearchTargetCfg_type);
		AddOptionType(builder, Option_type);
		AddDisabled(builder, Disabled);
		return EndIExploreSkillInteractComponent(builder);
	}

	public static void StartIExploreSkillInteractComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddExploreSkillUiResource(FlatBufferBuilder builder, StringOffset exploreSkillUiResourceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, exploreSkillUiResourceOffset.Value, 0);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TExploreSkillInteractOption optionType)
	{
		builder.AddByte(2, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(3, optionOffset, 0);
	}

	public static void AddPlayerStateRestritionId(FlatBufferBuilder builder, int playerStateRestritionId)
	{
		builder.AddInt(4, playerStateRestritionId, 0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, conditionOffset.Value, 0);
	}

	public static void AddSearchTargetCfgType(FlatBufferBuilder builder, TExploreSkillSearchTargetCfg searchTargetCfgType)
	{
		builder.AddByte(8, (byte)searchTargetCfgType, (byte)0);
	}

	public static void AddSearchTargetCfg(FlatBufferBuilder builder, int searchTargetCfgOffset)
	{
		builder.AddOffset(9, searchTargetCfgOffset, 0);
	}

	public static void AddIgnoresCollisionCfg(FlatBufferBuilder builder, Offset<IIgnoresCollisionCfg> ignoresCollisionCfgOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, ignoresCollisionCfgOffset.Value, 0);
	}

	public static void AddSelfInteractBlockDetectionKeys(FlatBufferBuilder builder, VectorOffset selfInteractBlockDetectionKeysOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, selfInteractBlockDetectionKeysOffset.Value, 0);
	}

	public static VectorOffset CreateSelfInteractBlockDetectionKeysVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSelfInteractBlockDetectionKeysVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSelfInteractBlockDetectionKeysVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSelfInteractBlockDetectionKeysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSelfInteractBlockDetectionKeysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IExploreSkillInteractComponent> EndIExploreSkillInteractComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillInteractComponent>(builder.EndTable());
	}

	public IExploreSkillInteractComponentT UnPack()
	{
		IExploreSkillInteractComponentT exploreSkillInteractComponentT = new IExploreSkillInteractComponentT();
		UnPackTo(exploreSkillInteractComponentT);
		return exploreSkillInteractComponentT;
	}

	public void UnPackTo(IExploreSkillInteractComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ExploreSkillUiResource = ExploreSkillUiResource;
		_o.Option = new TExploreSkillInteractOptionUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TExploreSkillInteractOption.IExploreSkillArrowInteractPoint:
			_o.Option.Value = (this.Option<IExploreSkillArrowInteractPoint>().HasValue ? this.Option<IExploreSkillArrowInteractPoint>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillCustom:
			_o.Option.Value = (this.Option<IExploreSkillCustom>().HasValue ? this.Option<IExploreSkillCustom>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillEavesdrop:
			_o.Option.Value = (this.Option<IExploreSkillEavesdrop>().HasValue ? this.Option<IExploreSkillEavesdrop>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillGraffitiPuzzle:
			_o.Option.Value = (this.Option<IExploreSkillGraffitiPuzzle>().HasValue ? this.Option<IExploreSkillGraffitiPuzzle>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillLonelyDollPollutant:
			_o.Option.Value = (this.Option<IExploreSkillLonelyDollPollutant>().HasValue ? this.Option<IExploreSkillLonelyDollPollutant>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillMechascoutDrag:
			_o.Option.Value = (this.Option<IExploreSkillMechascoutDrag>().HasValue ? this.Option<IExploreSkillMechascoutDrag>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillPullGiant:
			_o.Option.Value = (this.Option<IExploreSkillPullGiant>().HasValue ? this.Option<IExploreSkillPullGiant>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillPullStatue:
			_o.Option.Value = (this.Option<IExploreSkillPullStatue>().HasValue ? this.Option<IExploreSkillPullStatue>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillQuantumDiffusion:
			_o.Option.Value = (this.Option<IExploreSkillQuantumDiffusion>().HasValue ? this.Option<IExploreSkillQuantumDiffusion>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillRagDollCrushingRock:
			_o.Option.Value = (this.Option<IExploreSkillRagDollCrushingRock>().HasValue ? this.Option<IExploreSkillRagDollCrushingRock>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillRagDollDestroySolidRock:
			_o.Option.Value = (this.Option<IExploreSkillRagDollDestroySolidRock>().HasValue ? this.Option<IExploreSkillRagDollDestroySolidRock>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IExploreSkillStatueInteractPoint:
			_o.Option.Value = (this.Option<IExploreSkillStatueInteractPoint>().HasValue ? this.Option<IExploreSkillStatueInteractPoint>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IFollowShooterInteractPoint:
			_o.Option.Value = (this.Option<IFollowShooterInteractPoint>().HasValue ? this.Option<IFollowShooterInteractPoint>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IFoxJumpInteractPoint:
			_o.Option.Value = (this.Option<IFoxJumpInteractPoint>().HasValue ? this.Option<IFoxJumpInteractPoint>().Value.UnPack() : null);
			break;
		case TExploreSkillInteractOption.IMonsterSummonInteractPoint:
			_o.Option.Value = (this.Option<IMonsterSummonInteractPoint>().HasValue ? this.Option<IMonsterSummonInteractPoint>().Value.UnPack() : null);
			break;
		}
		_o.PlayerStateRestritionId = PlayerStateRestritionId;
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int i = 0; i < MatchRoleOptionLength; i++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(i);
			switch (MatchRoleOptionType(i))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(i).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(i).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(i).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(i).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.SearchTargetCfg = new TExploreSkillSearchTargetCfgUnion();
		_o.SearchTargetCfg.Type = SearchTargetCfgType;
		switch (SearchTargetCfgType)
		{
		case TExploreSkillSearchTargetCfg.IAngleWeight:
			_o.SearchTargetCfg.Value = (this.SearchTargetCfg<IAngleWeight>().HasValue ? this.SearchTargetCfg<IAngleWeight>().Value.UnPack() : null);
			break;
		case TExploreSkillSearchTargetCfg.IEnterScreenWeight:
			_o.SearchTargetCfg.Value = (this.SearchTargetCfg<IEnterScreenWeight>().HasValue ? this.SearchTargetCfg<IEnterScreenWeight>().Value.UnPack() : null);
			break;
		}
		_o.IgnoresCollisionCfg = (IgnoresCollisionCfg.HasValue ? IgnoresCollisionCfg.Value.UnPack() : null);
		_o.SelfInteractBlockDetectionKeys = new List<string>();
		for (int j = 0; j < SelfInteractBlockDetectionKeysLength; j++)
		{
			_o.SelfInteractBlockDetectionKeys.Add(SelfInteractBlockDetectionKeys(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExploreSkillInteractComponent> Pack(FlatBufferBuilder builder, IExploreSkillInteractComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset exploreSkillUiResourceOffset = ((_o.ExploreSkillUiResource == null) ? default(StringOffset) : builder.CreateString(_o.ExploreSkillUiResource));
		TExploreSkillInteractOption option_type = ((_o.Option != null) ? _o.Option.Type : TExploreSkillInteractOption.NONE);
		int optionOffset = ((_o.Option != null) ? TExploreSkillInteractOptionUnion.Pack(builder, _o.Option) : 0);
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.MatchRoleOption[i].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array2 = new int[_o.MatchRoleOption.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[j]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array2);
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		TExploreSkillSearchTargetCfg searchTargetCfg_type = ((_o.SearchTargetCfg != null) ? _o.SearchTargetCfg.Type : TExploreSkillSearchTargetCfg.NONE);
		int searchTargetCfgOffset = ((_o.SearchTargetCfg != null) ? TExploreSkillSearchTargetCfgUnion.Pack(builder, _o.SearchTargetCfg) : 0);
		Offset<IIgnoresCollisionCfg> ignoresCollisionCfgOffset = ((_o.IgnoresCollisionCfg == null) ? default(Offset<IIgnoresCollisionCfg>) : IIgnoresCollisionCfg.Pack(builder, _o.IgnoresCollisionCfg));
		VectorOffset selfInteractBlockDetectionKeysOffset = default;
		if (_o.SelfInteractBlockDetectionKeys != null)
		{
			StringOffset[] array3 = new StringOffset[_o.SelfInteractBlockDetectionKeys.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.SelfInteractBlockDetectionKeys[k]);
			}
			selfInteractBlockDetectionKeysOffset = CreateSelfInteractBlockDetectionKeysVector(builder, array3);
		}
		return CreateIExploreSkillInteractComponent(builder, _o.Disabled, exploreSkillUiResourceOffset, option_type, optionOffset, _o.PlayerStateRestritionId, matchRoleOption_typeOffset, matchRoleOptionOffset, conditionOffset, searchTargetCfg_type, searchTargetCfgOffset, ignoresCollisionCfgOffset, selfInteractBlockDetectionKeysOffset, _o.NullMask);
	}
}
