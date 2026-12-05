using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Google.Protobuf.Reflection;

internal sealed class FeatureSetDescriptor
{
	private static readonly ConcurrentDictionary<FeatureSet, FeatureSetDescriptor> cache = new ConcurrentDictionary<FeatureSet, FeatureSetDescriptor>();

	private static readonly IReadOnlyDictionary<Edition, FeatureSetDescriptor> descriptorsByEdition = BuildEditionDefaults();

	private const string DefaultsBase64 = "ChcYhAciACoQCAEQAhgCIAMoATACOAJAAQoXGOcHIgAqEAgCEAEYASACKAEwATgCQAEKFxjoByIMCAEQARgBIAIoATABKgQ4AkABIOYHKOgH";

	internal FeatureSet Proto { get; }

	internal FeatureSet.Types.FieldPresence FieldPresence => Proto.FieldPresence;

	internal FeatureSet.Types.RepeatedFieldEncoding RepeatedFieldEncoding => Proto.RepeatedFieldEncoding;

	internal FeatureSet.Types.MessageEncoding MessageEncoding => Proto.MessageEncoding;

	private static IReadOnlyDictionary<Edition, FeatureSetDescriptor> BuildEditionDefaults()
	{
		FeatureSetDefaults featureSetDefaults = FeatureSetDefaults.Parser.ParseFrom(Convert.FromBase64String("ChcYhAciACoQCAEQAhgCIAMoATACOAJAAQoXGOcHIgAqEAgCEAEYASACKAEwATgCQAEKFxjoByIMCAEQARgBIAIoATABKgQ4AkABIOYHKOgH"));
		Dictionary<Edition, FeatureSetDescriptor> dictionary = new Dictionary<Edition, FeatureSetDescriptor>();
		IEnumerable<Edition> enumerable = from e in (Edition[])Enum.GetValues(typeof(Edition))
			orderby e
			where e >= featureSetDefaults.MinimumEdition && e <= featureSetDefaults.MaximumEdition
			select e;
		FeatureSetDescriptor featureSetDescriptor = MaybeCreateDescriptor(Edition.Legacy);
		foreach (Edition item in enumerable)
		{
			featureSetDescriptor = (dictionary[item] = MaybeCreateDescriptor(item) ?? featureSetDescriptor);
		}
		return dictionary;
		FeatureSetDescriptor MaybeCreateDescriptor(Edition edition)
		{
			FeatureSetDefaults.Types.FeatureSetEditionDefault featureSetEditionDefault = featureSetDefaults.Defaults.SingleOrDefault((FeatureSetDefaults.Types.FeatureSetEditionDefault d) => d.Edition == edition);
			if (featureSetEditionDefault == null)
			{
				return null;
			}
			FeatureSet featureSet = new FeatureSet();
			featureSet.MergeFrom(featureSetEditionDefault.FixedFeatures);
			featureSet.MergeFrom(featureSetEditionDefault.OverridableFeatures);
			return new FeatureSetDescriptor(featureSet);
		}
	}

	internal static FeatureSetDescriptor GetEditionDefaults(Edition edition)
	{
		if (!descriptorsByEdition.TryGetValue(edition, out var value))
		{
			throw new ArgumentOutOfRangeException($"Unsupported edition: {edition}");
		}
		return value;
	}

	private FeatureSetDescriptor(FeatureSet proto)
	{
		Proto = proto;
	}

	public FeatureSetDescriptor MergedWith(FeatureSet overrides)
	{
		if (overrides == null)
		{
			return this;
		}
		FeatureSet featureSet = Proto.Clone();
		featureSet.MergeFrom(overrides);
		return cache.GetOrAdd(featureSet, (FeatureSet clone) => new FeatureSetDescriptor(clone));
	}
}
