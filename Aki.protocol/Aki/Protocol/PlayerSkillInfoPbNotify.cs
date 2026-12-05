using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlayerSkillInfoPbNotify)]
public sealed class PlayerSkillInfoPbNotify : IMessage<PlayerSkillInfoPbNotify>, IMessage, IEquatable<PlayerSkillInfoPbNotify>, IDeepCloneable<PlayerSkillInfoPbNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerSkillInfoPbFieldNumber = 12;

	private PlayerSkillInfoPb playerSkillInfoPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPb PlayerSkillInfoPb
	{
		get
		{
			return playerSkillInfoPb_;
		}
		set
		{
			playerSkillInfoPb_ = value;
		}
	}

	public static PlayerSkillInfoPbNotify Create()
	{
		return new PlayerSkillInfoPbNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPbNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPbNotify(PlayerSkillInfoPbNotify other)
		: this()
	{
		playerSkillInfoPb_ = ((other.playerSkillInfoPb_ != null) ? other.playerSkillInfoPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSkillInfoPbNotify Clone()
	{
		return new PlayerSkillInfoPbNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerSkillInfoPbNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerSkillInfoPbNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PlayerSkillInfoPb, other.PlayerSkillInfoPb))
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
		if (playerSkillInfoPb_ != null)
		{
			num ^= PlayerSkillInfoPb.GetHashCode();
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
		if (playerSkillInfoPb_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)PlayerSkillInfoPb);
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
		if (playerSkillInfoPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayerSkillInfoPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerSkillInfoPbNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.playerSkillInfoPb_ != null)
		{
			if (playerSkillInfoPb_ == null)
			{
				PlayerSkillInfoPb = new PlayerSkillInfoPb();
			}
			PlayerSkillInfoPb.MergeFrom(other.PlayerSkillInfoPb);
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
			if (num != 98)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (playerSkillInfoPb_ == null)
			{
				PlayerSkillInfoPb = new PlayerSkillInfoPb();
			}
			input.ReadMessage((IMessage)(object)PlayerSkillInfoPb);
		}
	}
}
