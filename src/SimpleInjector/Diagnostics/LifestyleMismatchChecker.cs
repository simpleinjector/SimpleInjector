// Copyright (c) Simple Injector Contributors. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for license information.

namespace SimpleInjector.Diagnostics
{
    using SimpleInjector.Advanced;

    internal static class LifestyleMismatchChecker
    {
        internal static bool HasLifestyleMismatch(Container container, KnownRelationship relationship)
        {
            Lifestyle componentLifestyle = relationship.Lifestyle;
            Lifestyle dependencyLifestyle = relationship.Dependency.Lifestyle;

            if (object.ReferenceEquals(componentLifestyle, dependencyLifestyle)
                && componentLifestyle != Lifestyle.Unknown)
            {
                return false;
            }

            var componentLength = componentLifestyle.ComponentLength(container);

            if (!container.Options.UseStrictLifestyleMismatchBehavior
                && componentLength <= Lifestyle.Scoped.Length)
            {
                return false;
            }

            var dependencyLength = dependencyLifestyle.DependencyLength(container);

            return componentLength > dependencyLength;
        }
    }
}