using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GachaResult : IMessage<GachaResult>, IMessage, IEquatable<GachaResult>, IDeepCloneable<GachaResult>, IBufferMessage
{
	private static readonly MessageParser<GachaResult> _parser = new MessageParser<GachaResult>((Func<GachaResult>)(() => new GachaResult()));

	private UnknownFieldSet _unknownFields;

	public const int GachaRewardFieldNumber = 1;

	private GachaReward gachaReward_;

	public const int ExtraRewardsFieldNumber = 2;

	private static readonly FieldCodec<GachaReward> _repeated_extraRewards_codec = FieldCodec.ForMessage<GachaReward>(18u, GachaReward.Parser);

	private readonly RepeatedField<GachaReward> extraRewards_ = new RepeatedField<GachaReward>();

	public const int BottomExtraRewardFieldNumber = 3;

	private GachaReward bottomExtraReward_;

	public const int TransformRewardsFieldNumber = 4;

	private static readonly FieldCodec<GachaReward> _repeated_transformRewards_codec = FieldCodec.ForMessage<GachaReward>(34u, GachaReward.Parser);

	private readonly RepeatedField<GachaReward> transformRewards_ = new RepeatedField<GachaReward>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GachaResult> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaReward GachaReward
	{
		get
		{
			return gachaReward_;
		}
		set
		{
			gachaReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaReward> ExtraRewards => extraRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaReward BottomExtraReward
	{
		get
		{
			return bottomExtraReward_;
		}
		set
		{
			bottomExtraReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GachaReward> TransformRewards => transformRewards_;

	public static GachaResult Create()
	{
		return new GachaResult();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaResult(GachaResult other)
		: this()
	{
		gachaReward_ = ((other.gachaReward_ != null) ? other.gachaReward_.Clone() : null);
		extraRewards_ = other.extraRewards_.Clone();
		bottomExtraReward_ = ((other.bottomExtraReward_ != null) ? other.bottomExtraReward_.Clone() : null);
		transformRewards_ = other.transformRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GachaResult Clone()
	{
		return new GachaResult(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GachaResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GachaResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GachaReward, other.GachaReward))
		{
			return false;
		}
		if (!extraRewards_.Equals(other.extraRewards_))
		{
			return false;
		}
		if (!object.Equals(BottomExtraReward, other.BottomExtraReward))
		{
			return false;
		}
		if (!transformRewards_.Equals(other.transformRewards_))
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
		if (gachaReward_ != null)
		{
			num ^= GachaReward.GetHashCode();
		}
		num ^= ((object)extraRewards_).GetHashCode();
		if (bottomExtraReward_ != null)
		{
			num ^= BottomExtraReward.GetHashCode();
		}
		num ^= ((object)transformRewards_).GetHashCode();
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
		if (gachaReward_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)GachaReward);
		}
		extraRewards_.WriteTo(ref output, _repeated_extraRewards_codec);
		if (bottomExtraReward_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)BottomExtraReward);
		}
		transformRewards_.WriteTo(ref output, _repeated_transformRewards_codec);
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
		if (gachaReward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GachaReward);
		}
		num += extraRewards_.CalculateSize(_repeated_extraRewards_codec);
		if (bottomExtraReward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BottomExtraReward);
		}
		num += transformRewards_.CalculateSize(_repeated_transformRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GachaResult other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gachaReward_ != null)
		{
			if (gachaReward_ == null)
			{
				GachaReward = new GachaReward();
			}
			GachaReward.MergeFrom(other.GachaReward);
		}
		extraRewards_.Add((IEnumerable<GachaReward>)other.extraRewards_);
		if (other.bottomExtraReward_ != null)
		{
			if (bottomExtraReward_ == null)
			{
				BottomExtraReward = new GachaReward();
			}
			BottomExtraReward.MergeFrom(other.BottomExtraReward);
		}
		transformRewards_.Add((IEnumerable<GachaReward>)other.transformRewards_);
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
				if (gachaReward_ == null)
				{
					GachaReward = new GachaReward();
				}
				input.ReadMessage((IMessage)(object)GachaReward);
				break;
			case 18u:
				extraRewards_.AddEntriesFrom(ref input, _repeated_extraRewards_codec);
				break;
			case 26u:
				if (bottomExtraReward_ == null)
				{
					BottomExtraReward = new GachaReward();
				}
				input.ReadMessage((IMessage)(object)BottomExtraReward);
				break;
			case 34u:
				transformRewards_.AddEntriesFrom(ref input, _repeated_transformRewards_codec);
				break;
			}
		}
	}
}
