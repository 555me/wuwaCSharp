using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerSceneAoiData : IMessage<PlayerSceneAoiData>, IMessage, IEquatable<PlayerSceneAoiData>, IDeepCloneable<PlayerSceneAoiData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DynamicEntityListFieldNumber = 1;

	private static readonly FieldCodec<DynamicEntityInformation> _repeated_dynamicEntityList_codec = FieldCodec.ForMessage<DynamicEntityInformation>(10u, DynamicEntityInformation.Parser);

	private readonly RepeatedField<DynamicEntityInformation> dynamicEntityList_ = new RepeatedField<DynamicEntityInformation>();

	public const int GenIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_genIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> genIds_ = new RepeatedField<long>();

	public const int EntitiesFieldNumber = 3;

	private static readonly FieldCodec<EntityPb> _repeated_entities_codec = FieldCodec.ForMessage<EntityPb>(26u, EntityPb.Parser);

	private readonly RepeatedField<EntityPb> entities_ = new RepeatedField<EntityPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DynamicEntityInformation> DynamicEntityList => dynamicEntityList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> GenIds => genIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityPb> Entities => entities_;

	public static PlayerSceneAoiData Create()
	{
		return new PlayerSceneAoiData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneAoiData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneAoiData(PlayerSceneAoiData other)
		: this()
	{
		dynamicEntityList_ = other.dynamicEntityList_.Clone();
		genIds_ = other.genIds_.Clone();
		entities_ = other.entities_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneAoiData Clone()
	{
		return new PlayerSceneAoiData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerSceneAoiData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerSceneAoiData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!dynamicEntityList_.Equals(other.dynamicEntityList_))
		{
			return false;
		}
		if (!genIds_.Equals(other.genIds_))
		{
			return false;
		}
		if (!entities_.Equals(other.entities_))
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
		num ^= ((object)dynamicEntityList_).GetHashCode();
		num ^= ((object)genIds_).GetHashCode();
		num ^= ((object)entities_).GetHashCode();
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
		dynamicEntityList_.WriteTo(ref output, _repeated_dynamicEntityList_codec);
		genIds_.WriteTo(ref output, _repeated_genIds_codec);
		entities_.WriteTo(ref output, _repeated_entities_codec);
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
		num += dynamicEntityList_.CalculateSize(_repeated_dynamicEntityList_codec);
		num += genIds_.CalculateSize(_repeated_genIds_codec);
		num += entities_.CalculateSize(_repeated_entities_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerSceneAoiData other)
	{
		if (other != null)
		{
			dynamicEntityList_.Add((IEnumerable<DynamicEntityInformation>)other.dynamicEntityList_);
			genIds_.Add((IEnumerable<long>)other.genIds_);
			entities_.Add((IEnumerable<EntityPb>)other.entities_);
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
			case 10u:
				dynamicEntityList_.AddEntriesFrom(ref input, _repeated_dynamicEntityList_codec);
				break;
			case 16u:
			case 18u:
				genIds_.AddEntriesFrom(ref input, _repeated_genIds_codec);
				break;
			case 26u:
				entities_.AddEntriesFrom(ref input, _repeated_entities_codec);
				break;
			}
		}
	}
}
