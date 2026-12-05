using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DecalInfo : IMessage<DecalInfo>, IMessage, IEquatable<DecalInfo>, IDeepCloneable<DecalInfo>, IBufferMessage
{
	private static readonly MessageParser<DecalInfo> _parser = new MessageParser<DecalInfo>((Func<DecalInfo>)(() => new DecalInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DecalIdFieldNumber = 1;

	private long decalId_;

	public const int SceneIdFieldNumber = 2;

	private int sceneId_;

	public const int PositionFieldNumber = 3;

	private Vector position_;

	public const int RotationFieldNumber = 4;

	private Vector rotation_;

	public const int EffectIdFieldNumber = 5;

	private int effectId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DecalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DecalId
	{
		get
		{
			return decalId_;
		}
		set
		{
			decalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SceneId
	{
		get
		{
			return sceneId_;
		}
		set
		{
			sceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Position
	{
		get
		{
			return position_;
		}
		set
		{
			position_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectId
	{
		get
		{
			return effectId_;
		}
		set
		{
			effectId_ = value;
		}
	}

	public static DecalInfo Create()
	{
		return new DecalInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DecalInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DecalInfo(DecalInfo other)
		: this()
	{
		decalId_ = other.decalId_;
		sceneId_ = other.sceneId_;
		position_ = ((other.position_ != null) ? other.position_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		effectId_ = other.effectId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DecalInfo Clone()
	{
		return new DecalInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DecalInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DecalInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DecalId != other.DecalId)
		{
			return false;
		}
		if (SceneId != other.SceneId)
		{
			return false;
		}
		if (!object.Equals(Position, other.Position))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (EffectId != other.EffectId)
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
		if (DecalId != 0L)
		{
			num ^= DecalId.GetHashCode();
		}
		if (SceneId != 0)
		{
			num ^= SceneId.GetHashCode();
		}
		if (position_ != null)
		{
			num ^= Position.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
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
		if (DecalId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(DecalId);
		}
		if (SceneId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SceneId);
		}
		if (position_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (EffectId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EffectId);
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
		if (DecalId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DecalId);
		}
		if (SceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneId);
		}
		if (position_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Position);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DecalInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.DecalId != 0L)
		{
			DecalId = other.DecalId;
		}
		if (other.SceneId != 0)
		{
			SceneId = other.SceneId;
		}
		if (other.position_ != null)
		{
			if (position_ == null)
			{
				Position = new Vector();
			}
			Position.MergeFrom(other.Position);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Vector();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.EffectId != 0)
		{
			EffectId = other.EffectId;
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
				DecalId = input.ReadInt64();
				break;
			case 16u:
				SceneId = input.ReadInt32();
				break;
			case 26u:
				if (position_ == null)
				{
					Position = new Vector();
				}
				input.ReadMessage((IMessage)(object)Position);
				break;
			case 34u:
				if (rotation_ == null)
				{
					Rotation = new Vector();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 40u:
				EffectId = input.ReadInt32();
				break;
			}
		}
	}
}
