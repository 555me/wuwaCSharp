using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SignActivity : IMessage<SignActivity>, IMessage, IEquatable<SignActivity>, IDeepCloneable<SignActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SignStateListFieldNumber = 1;

	private static readonly FieldCodec<SignState> _repeated_signStateList_codec = FieldCodec.ForEnum<SignState>(10u, (Func<SignState, int>)((SignState x) => (int)x), (Func<int, SignState>)((int x) => (SignState)x));

	private readonly RepeatedField<SignState> signStateList_ = new RepeatedField<SignState>();

	public const int RewardFreeFieldNumber = 2;

	private bool rewardFree_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SignState> SignStateList => signStateList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RewardFree
	{
		get
		{
			return rewardFree_;
		}
		set
		{
			rewardFree_ = value;
		}
	}

	public static SignActivity Create()
	{
		return new SignActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignActivity(SignActivity other)
		: this()
	{
		signStateList_ = other.signStateList_.Clone();
		rewardFree_ = other.rewardFree_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignActivity Clone()
	{
		return new SignActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SignActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SignActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!signStateList_.Equals(other.signStateList_))
		{
			return false;
		}
		if (RewardFree != other.RewardFree)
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
		num ^= ((object)signStateList_).GetHashCode();
		if (RewardFree)
		{
			num ^= RewardFree.GetHashCode();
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
		signStateList_.WriteTo(ref output, _repeated_signStateList_codec);
		if (RewardFree)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(RewardFree);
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
		num += signStateList_.CalculateSize(_repeated_signStateList_codec);
		if (RewardFree)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SignActivity other)
	{
		if (other != null)
		{
			signStateList_.Add((IEnumerable<SignState>)other.signStateList_);
			if (other.RewardFree)
			{
				RewardFree = other.RewardFree;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 10u:
				signStateList_.AddEntriesFrom(ref input, _repeated_signStateList_codec);
				break;
			case 16u:
				RewardFree = input.ReadBool();
				break;
			}
		}
	}
}
