using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterOrbitalCameraType_UnionUnion
{
	public IEnterOrbitalCameraType_Union Type { get; set; }

	public object Value { get; set; }

	public IEnterOrbitalCameraType_UnionUnion()
	{
		Type = IEnterOrbitalCameraType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnterOrbitalCameraTypeT AsIEnterOrbitalCameraType()
	{
		return As<IEnterOrbitalCameraTypeT>();
	}

	public static IEnterOrbitalCameraType_UnionUnion FromIEnterOrbitalCameraType(IEnterOrbitalCameraTypeT _ienterorbitalcameratype)
	{
		return new IEnterOrbitalCameraType_UnionUnion
		{
			Type = IEnterOrbitalCameraType_Union.IEnterOrbitalCameraType,
			Value = _ienterorbitalcameratype
		};
	}

	public IEnterOrbitalCameraControlByMoveT AsIEnterOrbitalCameraControlByMove()
	{
		return As<IEnterOrbitalCameraControlByMoveT>();
	}

	public static IEnterOrbitalCameraType_UnionUnion FromIEnterOrbitalCameraControlByMove(IEnterOrbitalCameraControlByMoveT _ienterorbitalcameracontrolbymove)
	{
		return new IEnterOrbitalCameraType_UnionUnion
		{
			Type = IEnterOrbitalCameraType_Union.IEnterOrbitalCameraControlByMove,
			Value = _ienterorbitalcameracontrolbymove
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnterOrbitalCameraType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnterOrbitalCameraType_Union.IEnterOrbitalCameraType => IEnterOrbitalCameraType.Pack(builder, _o.AsIEnterOrbitalCameraType()).Value, 
			IEnterOrbitalCameraType_Union.IEnterOrbitalCameraControlByMove => IEnterOrbitalCameraControlByMove.Pack(builder, _o.AsIEnterOrbitalCameraControlByMove()).Value, 
			_ => 0, 
		};
	}
}
