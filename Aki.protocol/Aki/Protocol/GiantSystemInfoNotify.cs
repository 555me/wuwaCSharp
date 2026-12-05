using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GiantSystemInfoNotify)]
public sealed class GiantSystemInfoNotify : IMessage<GiantSystemInfoNotify>, IMessage, IEquatable<GiantSystemInfoNotify>, IDeepCloneable<GiantSystemInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DisableGiantModelFieldNumber = 11;

	private bool disableGiantModel_;

	public const int GiantIdleTypeFieldNumber = 13;

	private GiantIdleNetType giantIdleType_;

	public const int GiantEcoInfosFieldNumber = 12;

	private static readonly FieldCodec<GiantEcoInfoPb> _repeated_giantEcoInfos_codec = FieldCodec.ForMessage<GiantEcoInfoPb>(98u, GiantEcoInfoPb.Parser);

	private readonly RepeatedField<GiantEcoInfoPb> giantEcoInfos_ = new RepeatedField<GiantEcoInfoPb>();

	public const int UnlockItemIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockItemIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockItemIds_ = new RepeatedField<int>();

	public const int GiantItemAccessPbsFieldNumber = 4;

	private static readonly FieldCodec<GiantItemAccessPb> _repeated_giantItemAccessPbs_codec = FieldCodec.ForMessage<GiantItemAccessPb>(34u, GiantItemAccessPb.Parser);

	private readonly RepeatedField<GiantItemAccessPb> giantItemAccessPbs_ = new RepeatedField<GiantItemAccessPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisableGiantModel
	{
		get
		{
			return disableGiantModel_;
		}
		set
		{
			disableGiantModel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantIdleNetType GiantIdleType
	{
		get
		{
			return giantIdleType_;
		}
		set
		{
			giantIdleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GiantEcoInfoPb> GiantEcoInfos => giantEcoInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockItemIds => unlockItemIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GiantItemAccessPb> GiantItemAccessPbs => giantItemAccessPbs_;

	public static GiantSystemInfoNotify Create()
	{
		return new GiantSystemInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantSystemInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantSystemInfoNotify(GiantSystemInfoNotify other)
		: this()
	{
		disableGiantModel_ = other.disableGiantModel_;
		giantIdleType_ = other.giantIdleType_;
		giantEcoInfos_ = other.giantEcoInfos_.Clone();
		unlockItemIds_ = other.unlockItemIds_.Clone();
		giantItemAccessPbs_ = other.giantItemAccessPbs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantSystemInfoNotify Clone()
	{
		return new GiantSystemInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantSystemInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantSystemInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DisableGiantModel != other.DisableGiantModel)
		{
			return false;
		}
		if (GiantIdleType != other.GiantIdleType)
		{
			return false;
		}
		if (!giantEcoInfos_.Equals(other.giantEcoInfos_))
		{
			return false;
		}
		if (!unlockItemIds_.Equals(other.unlockItemIds_))
		{
			return false;
		}
		if (!giantItemAccessPbs_.Equals(other.giantItemAccessPbs_))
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
		if (DisableGiantModel)
		{
			num ^= DisableGiantModel.GetHashCode();
		}
		if (GiantIdleType != GiantIdleNetType.Common)
		{
			num ^= GiantIdleType.GetHashCode();
		}
		num ^= ((object)giantEcoInfos_).GetHashCode();
		num ^= ((object)unlockItemIds_).GetHashCode();
		num ^= ((object)giantItemAccessPbs_).GetHashCode();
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
		giantItemAccessPbs_.WriteTo(ref output, _repeated_giantItemAccessPbs_codec);
		unlockItemIds_.WriteTo(ref output, _repeated_unlockItemIds_codec);
		if (DisableGiantModel)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(DisableGiantModel);
		}
		giantEcoInfos_.WriteTo(ref output, _repeated_giantEcoInfos_codec);
		if (GiantIdleType != GiantIdleNetType.Common)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)GiantIdleType);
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
		if (DisableGiantModel)
		{
			num += 2;
		}
		if (GiantIdleType != GiantIdleNetType.Common)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiantIdleType);
		}
		num += giantEcoInfos_.CalculateSize(_repeated_giantEcoInfos_codec);
		num += unlockItemIds_.CalculateSize(_repeated_unlockItemIds_codec);
		num += giantItemAccessPbs_.CalculateSize(_repeated_giantItemAccessPbs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantSystemInfoNotify other)
	{
		if (other != null)
		{
			if (other.DisableGiantModel)
			{
				DisableGiantModel = other.DisableGiantModel;
			}
			if (other.GiantIdleType != GiantIdleNetType.Common)
			{
				GiantIdleType = other.GiantIdleType;
			}
			giantEcoInfos_.Add((IEnumerable<GiantEcoInfoPb>)other.giantEcoInfos_);
			unlockItemIds_.Add((IEnumerable<int>)other.unlockItemIds_);
			giantItemAccessPbs_.Add((IEnumerable<GiantItemAccessPb>)other.giantItemAccessPbs_);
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
			case 34u:
				giantItemAccessPbs_.AddEntriesFrom(ref input, _repeated_giantItemAccessPbs_codec);
				break;
			case 40u:
			case 42u:
				unlockItemIds_.AddEntriesFrom(ref input, _repeated_unlockItemIds_codec);
				break;
			case 88u:
				DisableGiantModel = input.ReadBool();
				break;
			case 98u:
				giantEcoInfos_.AddEntriesFrom(ref input, _repeated_giantEcoInfos_codec);
				break;
			case 104u:
				GiantIdleType = (GiantIdleNetType)input.ReadEnum();
				break;
			}
		}
	}
}
