using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MoveSplineStatusNotify)]
public sealed class MoveSplineStatusNotify : IMessage<MoveSplineStatusNotify>, IMessage, IEquatable<MoveSplineStatusNotify>, IDeepCloneable<MoveSplineStatusNotify>, IBufferMessage
{
	public enum RuntimeDataOneofCase
	{
		None = 0,
		SceneItemRuntimeData = 13
	}

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 4;

	private long entityId_;

	public const int SplineEntityIdFieldNumber = 7;

	private int splineEntityId_;

	public const int MoveSplineConfigFieldNumber = 2;

	private MoveSplineConfig moveSplineConfig_;

	public const int MoveStatusFieldNumber = 12;

	private MoveStatus moveStatus_;

	public const int SceneItemRuntimeDataFieldNumber = 13;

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
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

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
	public MoveStatus MoveStatus
	{
		get
		{
			return moveStatus_;
		}
		set
		{
			moveStatus_ = value;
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

	public static MoveSplineStatusNotify Create()
	{
		return new MoveSplineStatusNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineStatusNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineStatusNotify(MoveSplineStatusNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		splineEntityId_ = other.splineEntityId_;
		moveSplineConfig_ = ((other.moveSplineConfig_ != null) ? other.moveSplineConfig_.Clone() : null);
		moveStatus_ = other.moveStatus_;
		if (other.RuntimeDataCase == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			SceneItemRuntimeData = other.SceneItemRuntimeData.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineStatusNotify Clone()
	{
		return new MoveSplineStatusNotify(this);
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
		return Equals(other as MoveSplineStatusNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoveSplineStatusNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (SplineEntityId != other.SplineEntityId)
		{
			return false;
		}
		if (!object.Equals(MoveSplineConfig, other.MoveSplineConfig))
		{
			return false;
		}
		if (MoveStatus != other.MoveStatus)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (SplineEntityId != 0)
		{
			num ^= SplineEntityId.GetHashCode();
		}
		if (moveSplineConfig_ != null)
		{
			num ^= MoveSplineConfig.GetHashCode();
		}
		if (MoveStatus != MoveStatus.Stop)
		{
			num ^= MoveStatus.GetHashCode();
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
		if (moveSplineConfig_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)MoveSplineConfig);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(EntityId);
		}
		if (SplineEntityId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SplineEntityId);
		}
		if (MoveStatus != MoveStatus.Stop)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)MoveStatus);
		}
		if (runtimeDataCase_ == RuntimeDataOneofCase.SceneItemRuntimeData)
		{
			output.WriteRawTag((byte)106);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (SplineEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineEntityId);
		}
		if (moveSplineConfig_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveSplineConfig);
		}
		if (MoveStatus != MoveStatus.Stop)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MoveStatus);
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
	public void MergeFrom(MoveSplineStatusNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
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
		if (other.MoveStatus != MoveStatus.Stop)
		{
			MoveStatus = other.MoveStatus;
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
			case 18u:
				if (moveSplineConfig_ == null)
				{
					MoveSplineConfig = new MoveSplineConfig();
				}
				input.ReadMessage((IMessage)(object)MoveSplineConfig);
				break;
			case 32u:
				EntityId = input.ReadInt64();
				break;
			case 56u:
				SplineEntityId = input.ReadInt32();
				break;
			case 96u:
				MoveStatus = (MoveStatus)input.ReadEnum();
				break;
			case 106u:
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
