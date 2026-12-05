using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AdviceComponentPb : IMessage<AdviceComponentPb>, IMessage, IEquatable<AdviceComponentPb>, IDeepCloneable<AdviceComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AdviceFieldNumber = 1;

	private PbAdvice advice_;

	public const int PlayerIdFieldNumber = 2;

	private int playerId_;

	public const int PlayerNameFieldNumber = 3;

	private string playerName_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbAdvice Advice
	{
		get
		{
			return advice_;
		}
		set
		{
			advice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PlayerName
	{
		get
		{
			return playerName_;
		}
		set
		{
			playerName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static AdviceComponentPb Create()
	{
		return new AdviceComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceComponentPb(AdviceComponentPb other)
		: this()
	{
		advice_ = ((other.advice_ != null) ? other.advice_.Clone() : null);
		playerId_ = other.playerId_;
		playerName_ = other.playerName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AdviceComponentPb Clone()
	{
		return new AdviceComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AdviceComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AdviceComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Advice, other.Advice))
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (PlayerName != other.PlayerName)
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
		if (advice_ != null)
		{
			num ^= Advice.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (PlayerName.Length != 0)
		{
			num ^= PlayerName.GetHashCode();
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
		if (advice_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Advice);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PlayerId);
		}
		if (PlayerName.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(PlayerName);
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
		if (advice_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Advice);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (PlayerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlayerName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AdviceComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.advice_ != null)
		{
			if (advice_ == null)
			{
				Advice = new PbAdvice();
			}
			Advice.MergeFrom(other.Advice);
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.PlayerName.Length != 0)
		{
			PlayerName = other.PlayerName;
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
			case 10u:
				if (advice_ == null)
				{
					Advice = new PbAdvice();
				}
				input.ReadMessage((IMessage)(object)Advice);
				break;
			case 16u:
				PlayerId = input.ReadInt32();
				break;
			case 26u:
				PlayerName = input.ReadString();
				break;
			}
		}
	}
}
