import {Context} from "../Context.js";
import {html} from "../Tags.js";
import "./DialogBox.js";

/**
 * A component that shares a given URL when clicked.
 */
export class ShareButton extends HTMLElement {

	/**
	 * Registers the component.
	 */
	static {
		customElements.define("share-button", this);
	}

	/**
	 * The caption of the dialog box displayed when the Web Share API is not supported.
	 */
	get caption(): string {
		return (this.getAttribute("caption") ?? "").trim();
	}
	set caption(value: string) {
		this.setAttribute("caption", value);
	}

	/**
	 * The URL of the link to share.
	 */
	get url(): URL {
		return new URL((this.getAttribute("url") ?? "").trim() || location.href);
	}
	set url(value: URL) {
		this.setAttribute("url", value.href);
	}

	/**
	 * Shares the link of the associated URL.
	 * @returns Completes when the link has been shared.
	 */
	async share(event: Event): Promise<void> {
		event.preventDefault();

		const url = this.url.href;
		if (typeof navigator.canShare == "function" && navigator.canShare({url})) await navigator.share({url});
		else {
			const message = html`
				Le lien suivant a été copié dans le presse-papiers :<br>
				<a class="text-break" href="${url}" target="_blank">${url}</a>`;

			await navigator.clipboard.writeText(url);
			await document.body.querySelector("dialog-box")?.alert(Context.Info, this.caption, message);
		}
	}
}

/**
 * Declaration merging.
 */
declare global {

	/**
	 * The map of HTML tag names.
	 */
	interface HTMLElementTagNameMap {
		"share-button": ShareButton;
	}
}
