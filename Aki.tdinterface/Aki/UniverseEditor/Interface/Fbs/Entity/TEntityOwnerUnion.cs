using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class TEntityOwnerUnion
{
	public TEntityOwner Type { get; set; }

	public object Value { get; set; }

	public TEntityOwnerUnion()
	{
		Type = TEntityOwner.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityOwnerEntityT AsIEntityOwnerEntity()
	{
		return As<IEntityOwnerEntityT>();
	}

	public static TEntityOwnerUnion FromIEntityOwnerEntity(IEntityOwnerEntityT _ientityownerentity)
	{
		return new TEntityOwnerUnion
		{
			Type = TEntityOwner.IEntityOwnerEntity,
			Value = _ientityownerentity
		};
	}

	public IEntityOwnerLevelPlayT AsIEntityOwnerLevelPlay()
	{
		return As<IEntityOwnerLevelPlayT>();
	}

	public static TEntityOwnerUnion FromIEntityOwnerLevelPlay(IEntityOwnerLevelPlayT _ientityownerlevelplay)
	{
		return new TEntityOwnerUnion
		{
			Type = TEntityOwner.IEntityOwnerLevelPlay,
			Value = _ientityownerlevelplay
		};
	}

	public IEntityOwnerQuestT AsIEntityOwnerQuest()
	{
		return As<IEntityOwnerQuestT>();
	}

	public static TEntityOwnerUnion FromIEntityOwnerQuest(IEntityOwnerQuestT _ientityownerquest)
	{
		return new TEntityOwnerUnion
		{
			Type = TEntityOwner.IEntityOwnerQuest,
			Value = _ientityownerquest
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEntityOwnerUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEntityOwner.IEntityOwnerEntity => IEntityOwnerEntity.Pack(builder, _o.AsIEntityOwnerEntity()).Value, 
			TEntityOwner.IEntityOwnerLevelPlay => IEntityOwnerLevelPlay.Pack(builder, _o.AsIEntityOwnerLevelPlay()).Value, 
			TEntityOwner.IEntityOwnerQuest => IEntityOwnerQuest.Pack(builder, _o.AsIEntityOwnerQuest()).Value, 
			_ => 0, 
		};
	}
}
