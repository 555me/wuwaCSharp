using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoiseRemovalBoarderBase_UnionUnion
{
	public INoiseRemovalBoarderBase_Union Type { get; set; }

	public object Value { get; set; }

	public INoiseRemovalBoarderBase_UnionUnion()
	{
		Type = INoiseRemovalBoarderBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INoiseRemovalBoarderBaseT AsINoiseRemovalBoarderBase()
	{
		return As<INoiseRemovalBoarderBaseT>();
	}

	public static INoiseRemovalBoarderBase_UnionUnion FromINoiseRemovalBoarderBase(INoiseRemovalBoarderBaseT _inoiseremovalboarderbase)
	{
		return new INoiseRemovalBoarderBase_UnionUnion
		{
			Type = INoiseRemovalBoarderBase_Union.INoiseRemovalBoarderBase,
			Value = _inoiseremovalboarderbase
		};
	}

	public INoiseRemovalBoxBoarderT AsINoiseRemovalBoxBoarder()
	{
		return As<INoiseRemovalBoxBoarderT>();
	}

	public static INoiseRemovalBoarderBase_UnionUnion FromINoiseRemovalBoxBoarder(INoiseRemovalBoxBoarderT _inoiseremovalboxboarder)
	{
		return new INoiseRemovalBoarderBase_UnionUnion
		{
			Type = INoiseRemovalBoarderBase_Union.INoiseRemovalBoxBoarder,
			Value = _inoiseremovalboxboarder
		};
	}

	public INoiseRemovalSphereBoarderT AsINoiseRemovalSphereBoarder()
	{
		return As<INoiseRemovalSphereBoarderT>();
	}

	public static INoiseRemovalBoarderBase_UnionUnion FromINoiseRemovalSphereBoarder(INoiseRemovalSphereBoarderT _inoiseremovalsphereboarder)
	{
		return new INoiseRemovalBoarderBase_UnionUnion
		{
			Type = INoiseRemovalBoarderBase_Union.INoiseRemovalSphereBoarder,
			Value = _inoiseremovalsphereboarder
		};
	}

	public static int Pack(FlatBufferBuilder builder, INoiseRemovalBoarderBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INoiseRemovalBoarderBase_Union.INoiseRemovalBoarderBase => INoiseRemovalBoarderBase.Pack(builder, _o.AsINoiseRemovalBoarderBase()).Value, 
			INoiseRemovalBoarderBase_Union.INoiseRemovalBoxBoarder => INoiseRemovalBoxBoarder.Pack(builder, _o.AsINoiseRemovalBoxBoarder()).Value, 
			INoiseRemovalBoarderBase_Union.INoiseRemovalSphereBoarder => INoiseRemovalSphereBoarder.Pack(builder, _o.AsINoiseRemovalSphereBoarder()).Value, 
			_ => 0, 
		};
	}
}
