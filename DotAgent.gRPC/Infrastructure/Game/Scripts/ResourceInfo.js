() => {
  const OverflowResources = [];

  const parseResource = (id) => {
    const element = document.getElementById(id);
    if (!element) return 0;
    const text = element.textContent.trim().replace(/\./g, "");

    if (
      element?.style?.color?.indexOf("255") > -1 ||
      element?.style?.color?.indexOf("#F00") > -1
    ) {
      OverflowResources.push(id);
    }

    return parseInt(text, 10) || 0;
  };

  const parseEnergy = () => {
    const selector =
      "a.resource-item.resource-item-energy.tooltip > div > span.resource-amount";
    const element = document.querySelector(selector);

    if (!element) return 0;
    const text = element.textContent.trim().replace(/\./g, "");
    return parseInt(text, 10) || 0;
  };

  return {
    Metal: parseResource("metal-amount"),
    Crystal: parseResource("crystal-amount"),
    Deuterium: parseResource("deuterium-amount"),
    Energy: parseEnergy(),
    OverflowResources,
  };
};
