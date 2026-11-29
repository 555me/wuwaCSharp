using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityOwnerInfo_UnionUnion
{
	public IEntityOwnerInfo_Union Type { get; set; }

	public object Value { get; set; }

	public IEntityOwnerInfo_UnionUnion()
	{
		Type = IEntityOwnerInfo_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityOwnerInfoT AsIEntityOwnerInfo()
	{
		return As<IEntityOwnerInfoT>();
	}

	public static IEntityOwnerInfo_UnionUnion FromIEntityOwnerInfo(IEntityOwnerInfoT _ientityownerinfo)
	{
		return new IEntityOwnerInfo_UnionUnion
		{
			Type = IEntityOwnerInfo_Union.IEntityOwnerInfo,
			Value = _ientityownerinfo
		};
	}

	public IEntityOwnerQuestT AsIEntityOwnerQuest()
	{
		return As<IEntityOwnerQuestT>();
	}

	public static IEntityOwnerInfo_UnionUnion FromIEntityOwnerQuest(IEntityOwnerQuestT _ientityownerquest)
	{
		return new IEntityOwnerInfo_UnionUnion
		{
			Type = IEntityOwnerInfo_Union.IEntityOwnerQuest,
			Value = _ientityownerquest
		};
	}

	public IEntityOwnerLevelPlayT AsIEntityOwnerLevelPlay()
	{
		return As<IEntityOwnerLevelPlayT>();
	}

	public static IEntityOwnerInfo_UnionUnion FromIEntityOwnerLevelPlay(IEntityOwnerLevelPlayT _ientityownerlevelplay)
	{
		return new IEntityOwnerInfo_UnionUnion
		{
			Type = IEntityOwnerInfo_Union.IEntityOwnerLevelPlay,
			Value = _ientityownerlevelplay
		};
	}

	public IEntityOwnerEntityT AsIEntityOwnerEntity()
	{
		return As<IEntityOwnerEntityT>();
	}

	public static IEntityOwnerInfo_UnionUnion FromIEntityOwnerEntity(IEntityOwnerEntityT _ientityownerentity)
	{
		return new IEntityOwnerInfo_UnionUnion
		{
			Type = IEntityOwnerInfo_Union.IEntityOwnerEntity,
			Value = _ientityownerentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEntityOwnerInfo_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEntityOwnerInfo_Union.IEntityOwnerInfo => IEntityOwnerInfo.Pack(builder, _o.AsIEntityOwnerInfo()).Value, 
			IEntityOwnerInfo_Union.IEntityOwnerQuest => IEntityOwnerQuest.Pack(builder, _o.AsIEntityOwnerQuest()).Value, 
			IEntityOwnerInfo_Union.IEntityOwnerLevelPlay => IEntityOwnerLevelPlay.Pack(builder, _o.AsIEntityOwnerLevelPlay()).Value, 
			IEntityOwnerInfo_Union.IEntityOwnerEntity => IEntityOwnerEntity.Pack(builder, _o.AsIEntityOwnerEntity()).Value, 
			_ => 0, 
		};
	}
}
