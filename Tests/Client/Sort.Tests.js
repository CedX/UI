/* eslint-disable max-lines-per-function */
import {Sort, SortDirection} from "@cedx/ui/Sort.js";

/**
 * Tests the features of the {@link Sort} class.
 */
describe("Sort", () => {
	describe("add()", () => {
		it("should append a new property to the end", () => {
			const sort = new Sort;
			sort.should.be.empty;

			let sortedProperty = sort.add(["Name1", SortDirection.Descending]);
			sort.should.have.lengthOf(1);
			sortedProperty.property.should.equal("Name1");
			sortedProperty.direction.should.equal(SortDirection.Descending);

			sortedProperty = sort.add("Name2");
			sort.should.have.lengthOf(2);
			sortedProperty.property.should.equal("Name2");
			sortedProperty.direction.should.equal(SortDirection.Ascending);
		});
	});

	describe("clear()", () => {
		it("should empty the sort", () => {
			const sort = new Sort("foo");
			sort.should.have.lengthOf(1);
			sort.clear();
			sort.should.be.empty;
		});
	});

	describe("compare()", () => {
		const x = {index: 1, name: "abc", type: "object"};
		const y = {index: 2, name: "xyz", type: "object"};

		it("should return zero if the two objects are considered equal", () => {
			new Sort("type").compare(x, y).should.equal(0);
			new Sort(["type", SortDirection.Descending]).compare(x, y).should.equal(0);
		});

		it("should return a negative number if the first object is before the second", () => {
			new Sort("index").compare(x, y).should.be.lessThan(0);
			new Sort("name").compare(x, y).should.be.lessThan(0);
			new Sort(["type", SortDirection.Ascending], ["index", SortDirection.Ascending]).compare(x, y).should.be.lessThan(0);
		});

		it("should return a positive number if the first object is after the second", () => {
			new Sort(["index", SortDirection.Descending]).compare(x, y).should.be.greaterThan(0);
			new Sort(["name", SortDirection.Descending]).compare(x, y).should.be.greaterThan(0);
			new Sort(["type", SortDirection.Descending], ["index", SortDirection.Descending]).compare(x, y).should.be.greaterThan(0);
		});
	});

	describe("contains()", () => {
		const sort = new Sort("Key");

		it("should return `true` for an existing property", () =>
			sort.contains("Key").should.be.true);

		it("should return `false` for an unknown property", () => {
			sort.contains("KEY").should.be.false;
			sort.contains("foo").should.be.false;
		});
	});

	describe("get()", () => {
		const sort = new Sort(["ID", SortDirection.Descending], ["Name", SortDirection.Ascending]);

		it("should return the property at the specified index", () => {
			sort.get(0).should.deep.equal({property: "ID", direction: SortDirection.Descending});
			sort.get(1).should.deep.equal({property: "Name", direction: SortDirection.Ascending});
		});

		it("should return the property with the specified name", () => {
			sort.get("ID").should.equal(sort.get(0));
			sort.get("Name").should.equal(sort.get(1));
		});

		it("should throw an error if the specified property does not exist", () =>
			(() => sort.get("foo")).should.throw);
	});

	describe("getDirection()", () => {
		const sort = new Sort(["ID", SortDirection.Descending], ["Name", SortDirection.Ascending]);

		it("should return the corresponding direction for an existing property", () => {
			should.equal(sort.getDirection("ID"), SortDirection.Descending);
			should.equal(sort.getDirection("Name"), SortDirection.Ascending);
		});

		it("should return `null` for an unknown property", () =>
			should.not.exist(sort.getDirection("foo")));
	});

	describe("getIcon()", () => {
		const sort = new Sort(["ID", SortDirection.Descending], ["Name", SortDirection.Ascending]);

		it("should return the icon corresponding to the sort direction", () => {
			sort.getIcon("ID").should.equal("arrow_downward");
			sort.getIcon("Name").should.equal("arrow_upward");
			sort.getIcon("foo").should.equal("swap_vert");
		});
	});

	describe("indexOf()", () => {
		const sort = new Sort(["ID", SortDirection.Descending], ["Name", SortDirection.Ascending]);

		it("should return the index of an existing property", () => {
			sort.indexOf("ID").should.equal(0);
			sort.indexOf("Name").should.equal(1);
		});

		it("should return `-1` for an unknown property", () =>
			sort.indexOf("foo").should.equal(-1));
	});

	describe("insert()", () => {
		const sort = new Sort("foo");

		it("should prepend a new property to the start", () => {
			sort.insert(0, ["bar", SortDirection.Descending]);
			sort.should.deep.equal([
				{property: "bar", direction: SortDirection.Descending},
				{property: "foo", direction: SortDirection.Ascending}
			]);
		});

		it("should insert a new property at the specified index", () => {
			sort.insert(1, ["baz", SortDirection.Ascending]);
			sort.should.deep.equal([
				{property: "bar", direction: SortDirection.Descending},
				{property: "baz", direction: SortDirection.Ascending},
				{property: "foo", direction: SortDirection.Ascending}
			]);
		});

		it("should append a new property to the end", () => {
			sort.insert(3, ["qux", SortDirection.Descending]);
			sort.should.deep.equal([
				{property: "bar", direction: SortDirection.Descending},
				{property: "baz", direction: SortDirection.Ascending},
				{property: "foo", direction: SortDirection.Ascending},
				{property: "qux", direction: SortDirection.Descending}
			]);
		});

		it("should throw an error if the specified index is out of range", () =>
			(() => sort.insert(-1, "error")).should.throw);
	});

	describe("parse()", () => {
		it("should return an empty sort for an empty string", () =>
			Sort.parse("").should.be.empty);

		it("should return an ascending direction for a property without prefix", () =>
			Sort.parse("foo").should.deep.equal([
				{property: "foo", direction: SortDirection.Ascending}
			]));

		it("should return a descending direction for a property with a '-' prefix", () =>
			Sort.parse("foo, -bar").should.deep.equal([
				{property: "foo", direction: SortDirection.Ascending},
				{property: "bar", direction: SortDirection.Descending}
			]));
	});

	describe("remove()", () => {
		it("should properly remove entries", () => {
			const sort = new Sort;
			const id = sort.add("ID");
			const name = sort.add("Name");

			sort.should.have.lengthOf(2);
			sort.remove(id).should.be.true;
			sort.should.have.lengthOf(1);

			sort.remove(name).should.be.true;
			sort.should.be.empty;
			sort.remove(name).should.be.false;
		});
	});

	describe("removeAt()", () => {
		const sort = new Sort(["ID", SortDirection.Descending], ["Name", SortDirection.Ascending]);

		it("should properly remove entries", () => {
			sort.should.have.lengthOf(2);
			sort.removeAt(0);
			sort.should.have.lengthOf(1);
			sort.removeAt("Name");
			sort.should.be.empty;
		});

		it("should throw an error if the specified property does not exist", () =>
			(() => sort.removeAt("foo")).should.throw);
	});

	describe("toString()", () => {
		it("should return an empty string for an empty sort", () =>
			String(new Sort).should.equal(""));

		it("should return the property for an ascending direction", () =>
			String(new Sort("foo")).should.equal("foo"));

		it("should return the property with a '-' prefix for a descending direction", () =>
			String(Sort.parse("foo, -bar")).should.equal("foo,-bar"));
	});
});
