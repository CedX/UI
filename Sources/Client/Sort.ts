/**
 * Specifies the direction of a sorted property.
 */
export const SortDirection = Object.freeze({
	Ascending: "Ascending",
	Descending: "Descending"
});

/**
 * Specifies the direction of a sorted property.
 */
export type SortDirection = typeof SortDirection[keyof typeof SortDirection];

/**
 * Holds the name of a property and the direction to sort by.
 */
export interface SortedProperty {

	/**
	 * The name of the property to sort.
	 */
	property: string;

	/**
	 * The sort direction.
	 */
	direction: SortDirection;
}

/**
 * Represents a property to be sorted.
 */
export type SortedPropertyLike = SortedProperty|string|[string, SortDirection]

/**
 * A collection of hints describing the sort order of properties.
 */
export class Sort extends Array<SortedProperty> {

	/**
	 * Creates a new sort.
	 * @param properties The list of properties to sort.
	 */
	constructor(...properties: SortedPropertyLike[]) {
		super();
		for (const property of properties) this.push(Sort.#toSortedProperty(property));
	}

	/**
	 * Creates a new sort from the specified string.
	 * @param value A string representing a sort.
	 * @returns The sort corresponding to the specified string.
	 */
	static parse(value: string): Sort {
		return new this(...(value ? value.split(",") : []).map(token => token.trim()).filter(token => token.length > 0).map(token => {
			const direction = token.startsWith("-") ? SortDirection.Descending : SortDirection.Ascending;
			const property = direction == SortDirection.Descending ? token.slice(1) : token;
			return {property, direction};
		}));
	}

	/**
	 * Adds a new property to the end of this sort.
	 * @param property The property to add.
	 * @returns The newly added property.
	 */
	add(property: SortedPropertyLike): SortedProperty {
		const sortedProperty = Sort.#toSortedProperty(property);
		this.push(sortedProperty);
		return sortedProperty;
	}

	/**
	 * Removes all properties from this sort.
	 */
	clear(): void {
		this.length = 0;
	}

	/**
	 * Compares the specified objects, according to the current sort properties.
	 * @param x The first object to compare.
	 * @param y The second object to compare.
	 * @returns A value indicating the relationship between the two objects.
	 */
	compare(x: object, y: object): number {
		for (const {property, direction} of this) {
			const xAttr = Reflect.get(x, property); // eslint-disable-line @typescript-eslint/no-unsafe-assignment
			const yAttr = Reflect.get(y, property); // eslint-disable-line @typescript-eslint/no-unsafe-assignment
			const value = xAttr > yAttr ? 1 : (xAttr < yAttr ? -1 : 0);
			if (value) return direction == SortDirection.Ascending ? value : -value;
		}

		return 0;
	}

	/**
	 * Returns a value indicating whether the specified property exists in this sort.
	 * @param property The property to test.
	 * @returns `true` if the specified property exists in this sort, otherwise `false`.
	 */
	contains(property: string|SortedProperty): boolean {
		return typeof property == "string" ? this.some(({property: key}) => key == property) : this.includes(property);
	}

	/**
	 * Gets the property at the specified index or with the specified name.
	 * @param indexOrName The index or name of the property to get.
	 * @returns The property at the specified index or with the specified name.
	 * @throws `RangeError` when the specified index is out of range.
	 */
	get(indexOrName: number|string): SortedProperty {
		const index = typeof indexOrName == "string" ? this.indexOf(indexOrName) : indexOrName;
		if (index < 0 || index >= this.length) throw new RangeError("Index is out of range.");
		return this[index];
	}

	/**
	 * Gets the direction associated with the property at the specified index or with the specified name.
	 * @param indexOrName The index or name of the property to get.
	 * @returns The direction associated with the specified property, or `null` if the property doesn't exist.
	 */
	getDirection(indexOrName: number|string): SortDirection|null {
		const index = typeof indexOrName == "string" ? this.indexOf(indexOrName) : indexOrName;
		return index < 0 || index >= this.length ? null : this[index].direction;
	}

	/**
	 * Gets the icon corresponding to the specified property.
	 * @param property The property name.
	 * @returns The icon corresponding to the specified property.
	 */
	getIcon(property: string): string {
		switch (this.getDirection(property)) {
			case SortDirection.Ascending: return "arrow_upward";
			case SortDirection.Descending: return "arrow_downward";
			default: return "swap_vert";
		}
	}

	/**
	 * Gets the index of the specified property.
	 * @param property The property name.
	 * @returns The index of the specified property, or `-1` if the property is not found.
	 */
	override indexOf(property: string|SortedProperty): number {
		return typeof property == "string" ? this.findIndex(({property: key}) => key == property) : super.indexOf(property);
	}

	/**
	 * Inserts the specified property into this sort at the specified index.
	 * @param index The position in this sort.
	 * @param property The property to insert.
	 * @throws `RangeError` when the specified index is out of range.
	 */
	insert(index: number, property: SortedPropertyLike): void {
		if (index < 0 || index > this.length) throw new RangeError("Index is out of range.");
		this.splice(index, 0, Sort.#toSortedProperty(property));
	}

	/**
	 * Removes the specified property from this sort.
	 * @param property The property to remove.
	 * @returns `true` if the property was successfully removed, otherwise `false`.
	 */
	remove(property: SortedProperty): boolean {
		const index = this.indexOf(property);
		return index >= 0 ? this.splice(index, 1).length > 0 : false;
	}

	/**
	 * Removes the property at the specified index or with the specified name.
	 * @param indexOrName The index or name of the property to remove.
	 * @throws `RangeError` when the specified index is out of range.
	 */
	removeAt(indexOrName: number|string): void {
		const index = typeof indexOrName == "string" ? this.indexOf(indexOrName) : indexOrName;
		if (index < 0 || index >= this.length) throw new RangeError("Index is out of range.");
		this.splice(index, 1);
	}

	/**
	 * Returns a string representation of this object.
	 * @returns The string representation of this object.
	 */
	override toString(): string {
		return Array.from(this).map(({property, direction}) => `${direction == SortDirection.Descending ? "-" : ""}${property}`).join(",");
	}

	/**
	 * Converts the specified object to a sorted property.
	 * @param value The value to convert.
	 * @returns The sorted property corresponding to the specified object.
	 */
	static #toSortedProperty(value: SortedPropertyLike): SortedProperty {
		if (typeof value == "string") return {property: value, direction: SortDirection.Ascending};
		if (Array.isArray(value)) return {property: value[0], direction: value[1]};
		return value;
	}
}
