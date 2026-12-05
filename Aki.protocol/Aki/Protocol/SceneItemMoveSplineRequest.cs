using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneItemMoveSplineRequest)]
public sealed class SceneItemMoveSplineRequest : IMessage<SceneItemMoveSplineRequest>, IMessage, IEquatable<SceneItemMoveSplineRequest>, IDeepCloneable<SceneItemMoveSplineRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 5;

	private long entityId_;

	public const int SplineEntityIdFieldNumber = 8;

	private int splineEntityId_;

	public const int MoveStatusFieldNumber = 2;

	private MoveStatus moveStatus_;

	public const int RuntimeDataFieldNumber = 6;

	private SceneItemSplineRuntimeData runtimeData_;

	public const int MoveSplineConfigFieldNumber = 13;

	private MoveSplineConfig moveSplineConfig_;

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
	public SceneItemSplineRuntimeData RuntimeData
	{
		get
		{
			return runtimeData_;
		}
		set
		{
			runtimeData_ = value;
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

	public static SceneItemMoveSplineRequest Create()
	{
		return new SceneItemMoveSplineRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveSplineRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveSplineRequest(SceneItemMoveSplineRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		splineEntityId_ = other.splineEntityId_;
		moveStatus_ = other.moveStatus_;
		runtimeData_ = ((other.runtimeData_ != null) ? other.runtimeData_.Clone() : null);
		moveSplineConfig_ = ((other.moveSplineConfig_ != null) ? other.moveSplineConfig_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveSplineRequest Clone()
	{
		return new SceneItemMoveSplineRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemMoveSplineRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemMoveSplineRequest other)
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
		if (MoveStatus != other.MoveStatus)
		{
			return false;
		}
		if (!object.Equals(RuntimeData, other.RuntimeData))
		{
			return false;
		}
		if (!object.Equals(MoveSplineConfig, other.MoveSplineConfig))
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
		if (MoveStatus != MoveStatus.Stop)
		{
			num ^= MoveStatus.GetHashCode();
		}
		if (runtimeData_ != null)
		{
			num ^= RuntimeData.GetHashCode();
		}
		if (moveSplineConfig_ != null)
		{
			num ^= MoveSplineConfig.GetHashCode();
		}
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
		if (MoveStatus != MoveStatus.Stop)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)MoveStatus);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(EntityId);
		}
		if (runtimeData_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)RuntimeData);
		}
		if (SplineEntityId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(SplineEntityId);
		}
		if (moveSplineConfig_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)MoveSplineConfig);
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
		if (MoveStatus != MoveStatus.Stop)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MoveStatus);
		}
		if (runtimeData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RuntimeData);
		}
		if (moveSplineConfig_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveSplineConfig);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemMoveSplineRequest other)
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
		if (other.MoveStatus != MoveStatus.Stop)
		{
			MoveStatus = other.MoveStatus;
		}
		if (other.runtimeData_ != null)
		{
			if (runtimeData_ == null)
			{
				RuntimeData = new SceneItemSplineRuntimeData();
			}
			RuntimeData.MergeFrom(other.RuntimeData);
		}
		if (other.moveSplineConfig_ != null)
		{
			if (moveSplineConfig_ == null)
			{
				MoveSplineConfig = new MoveSplineConfig();
			}
			MoveSplineConfig.MergeFrom(other.MoveSplineConfig);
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
			case 16u:
				MoveStatus = (MoveStatus)input.ReadEnum();
				break;
			case 40u:
				EntityId = input.ReadInt64();
				break;
			case 50u:
				if (runtimeData_ == null)
				{
					RuntimeData = new SceneItemSplineRuntimeData();
				}
				input.ReadMessage((IMessage)(object)RuntimeData);
				break;
			case 64u:
				SplineEntityId = input.ReadInt32();
				break;
			case 106u:
				if (moveSplineConfig_ == null)
				{
					MoveSplineConfig = new MoveSplineConfig();
				}
				input.ReadMessage((IMessage)(object)MoveSplineConfig);
				break;
			}
		}
	}
}
