using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SceneItemMoveTargetRequest)]
public sealed class SceneItemMoveTargetRequest : IMessage<SceneItemMoveTargetRequest>, IMessage, IEquatable<SceneItemMoveTargetRequest>, IDeepCloneable<SceneItemMoveTargetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoveInfoFieldNumber = 4;

	private SceneItemMoveTargetInfo moveInfo_;

	public const int SceneOwnerIdFieldNumber = 8;

	private int sceneOwnerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetInfo MoveInfo
	{
		get
		{
			return moveInfo_;
		}
		set
		{
			moveInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SceneOwnerId
	{
		get
		{
			return sceneOwnerId_;
		}
		set
		{
			sceneOwnerId_ = value;
		}
	}

	public static SceneItemMoveTargetRequest Create()
	{
		return new SceneItemMoveTargetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetRequest(SceneItemMoveTargetRequest other)
		: this()
	{
		moveInfo_ = ((other.moveInfo_ != null) ? other.moveInfo_.Clone() : null);
		sceneOwnerId_ = other.sceneOwnerId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetRequest Clone()
	{
		return new SceneItemMoveTargetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemMoveTargetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemMoveTargetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MoveInfo, other.MoveInfo))
		{
			return false;
		}
		if (SceneOwnerId != other.SceneOwnerId)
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
		if (moveInfo_ != null)
		{
			num ^= MoveInfo.GetHashCode();
		}
		if (SceneOwnerId != 0)
		{
			num ^= SceneOwnerId.GetHashCode();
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
		if (moveInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)MoveInfo);
		}
		if (SceneOwnerId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(SceneOwnerId);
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
		if (moveInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveInfo);
		}
		if (SceneOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneOwnerId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemMoveTargetRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.moveInfo_ != null)
		{
			if (moveInfo_ == null)
			{
				MoveInfo = new SceneItemMoveTargetInfo();
			}
			MoveInfo.MergeFrom(other.MoveInfo);
		}
		if (other.SceneOwnerId != 0)
		{
			SceneOwnerId = other.SceneOwnerId;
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
			case 34u:
				if (moveInfo_ == null)
				{
					MoveInfo = new SceneItemMoveTargetInfo();
				}
				input.ReadMessage((IMessage)(object)MoveInfo);
				break;
			case 64u:
				SceneOwnerId = input.ReadInt32();
				break;
			}
		}
	}
}
