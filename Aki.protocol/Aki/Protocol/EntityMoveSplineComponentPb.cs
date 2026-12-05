using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityMoveSplineComponentPb : IMessage<EntityMoveSplineComponentPb>, IMessage, IEquatable<EntityMoveSplineComponentPb>, IDeepCloneable<EntityMoveSplineComponentPb>, IBufferMessage
{
	public enum RuntimeDataOneofCase
	{
		None = 0,
		SceneItemRuntimeData = 11
	}

	private UnknownFieldSet _unknownFields;

	public const int SplineEntityIdFieldNumber = 1;

	private int splineEntityId_;

	public const int MoveSplineConfigFieldNumber = 2;

	private MoveSplineConfig moveSplineConfig_;

	public const int SceneItemRuntimeDataFieldNumber = 11;

	private object runtimeData_;

	private RuntimeDataOneofCase runtimeDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SplineEntityId
	{
		get
		{
			return splineEntityId_;
		}
		set
		{
			splineEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineConfig MoveSplineConfig
	{
		get
		{
			return moveSplineConfig_;
		}
		set
		{
			moveSplineConfig_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSplineRuntimeData SceneItemRuntimeData
	{
		get
		{
			if (runtimeDataCase_ != RuntimeDataOneofCase.SceneItemRuntimeData)
			{
				return null;
			}
			return (SceneItemSplineRuntimeData)runtimeData_;
		}
		set
		{
			runtimeData_ = value;
			runtimeDataCase_ = ((value != null) ? RuntimeDataOneofCase.SceneItemRuntimeData : RuntimeDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RuntimeDataOneofCase RuntimeDataCase => runtimeDataCase_;

	public static EntityMoveSplineComponentPb Create()
	{
		return new EntityMoveSplineComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMoveSplineComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMoveSplineComponentPb(EntityMoveSplineComponentPb other)
		: this()
	{
		splineEntityId_ = other.splineEntityId_;
		moveSplineConfig_ = ((other.moveSplineConfig_ != null) ? other.moveSplineConfig_.Clone() : null);
		if (other.RuntimeDataCase == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			SceneItemRuntimeData = other.SceneItemRuntimeData.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMoveSplineComponentPb Clone()
	{
		return new EntityMoveSplineComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRuntimeData()
	{
		runtimeDataCase_ = RuntimeDataOneofCase.None;
		runtimeData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityMoveSplineComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityMoveSplineComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SplineEntityId != other.SplineEntityId)
		{
			return false;
		}
		if (!object.Equals(MoveSplineConfig, other.MoveSplineConfig))
		{
			return false;
		}
		if (!object.Equals(SceneItemRuntimeData, other.SceneItemRuntimeData))
		{
			return false;
		}
		if (RuntimeDataCase != other.RuntimeDataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (SplineEntityId != 0)
		{
			num ^= SplineEntityId.GetHashCode();
		}
		if (moveSplineConfig_ != null)
		{
			num ^= MoveSplineConfig.GetHashCode();
		}
		if (runtimeDataCase_ == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			num ^= SceneItemRuntimeData.GetHashCode();
		}
		num ^= (int)runtimeDataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (SplineEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SplineEntityId);
		}
		if (moveSplineConfig_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)MoveSplineConfig);
		}
		if (runtimeDataCase_ == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SceneItemRuntimeData);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (SplineEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineEntityId);
		}
		if (moveSplineConfig_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveSplineConfig);
		}
		if (runtimeDataCase_ == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneItemRuntimeData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityMoveSplineComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SplineEntityId != 0)
		{
			SplineEntityId = other.SplineEntityId;
		}
		if (other.moveSplineConfig_ != null)
		{
			if (moveSplineConfig_ == null)
			{
				MoveSplineConfig = new MoveSplineConfig();
			}
			MoveSplineConfig.MergeFrom(other.MoveSplineConfig);
		}
		if (other.RuntimeDataCase == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			if (SceneItemRuntimeData == null)
			{
				SceneItemRuntimeData = new SceneItemSplineRuntimeData();
			}
			SceneItemRuntimeData.MergeFrom(other.SceneItemRuntimeData);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				SplineEntityId = input.ReadInt32();
				break;
			case 18u:
				if (moveSplineConfig_ == null)
				{
					MoveSplineConfig = new MoveSplineConfig();
				}
				input.ReadMessage((IMessage)(object)MoveSplineConfig);
				break;
			case 90u:
			{
				SceneItemSplineRuntimeData sceneItemSplineRuntimeData = new SceneItemSplineRuntimeData();
				if (runtimeDataCase_ == RuntimeDataOneofCase.SceneItemRuntimeData)
				{
					sceneItemSplineRuntimeData.MergeFrom(SceneItemRuntimeData);
				}
				input.ReadMessage((IMessage)(object)sceneItemSplineRuntimeData);
				SceneItemRuntimeData = sceneItemSplineRuntimeData;
				break;
			}
			}
		}
	}
}
