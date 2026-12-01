# DocuSign plugin – configuration guide

The plugin sends attachments of workflow instances for signing in DocuSign, tracks the signing progress, and downloads the signed documents back to the instance. Documents are sent to DocuSign in an **envelope** – one envelope can contain several documents and several signers.

## Before you start

- Ask your administrator to set up a DocuSign connection in WEBCON. You will select it in every action.
- Add two text form fields to the form (they can be hidden): one for the envelope ID and one for the IDs of the sent documents. The other actions use them.
- A typical setup: use **Send envelope** on the path that sends the documents, let the cyclical action **Check status of all documents** move the waiting instances on, and use **Download documents** on the success path to save the signed files in the instance.

## Common settings

Every action has the **DocuSign API settings** group:

- **Connection to DocuSign** – the connection set up by your administrator.
- **Use proxy** – select it if your organization connects to the internet through a proxy server (ask your administrator).

## Send envelope

Sends the selected attachments of the instance for signing in DocuSign. Every person on the signers list gets an email with a link to sign. Add the action on the path after which the documents should go out for signing. The ID of the new envelope is saved on the form and is needed by the other actions.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Output parameters**
  - **Copy Envelope ID to field** – the text form field where the action saves the envelope ID.
  - **Copy sent document ID to field** – the text form field for information about the sent files. The Download documents action uses it.
- **Attachment selection**
  - **Selection mode** – "Category" selects attachments by category, "SQL query" by a query prepared by your administrator.
  - **Category mode** – "ID" is one selected category, "All" is all attachments of the instance, "None" is only attachments without a category.
  - **Category ID** – the category of the attachments to sign. Required when the category mode is "ID".
  - **Regex expression** – an optional file name filter, for example `\.pdf$` selects only PDF files.
  - **SQL query** – used only in the "SQL query" mode. Usually prepared by your administrator.
- **Message content**
  - **Subject** – the subject of the email to the signers, up to 100 characters.
  - **Content** – the body of the email, up to 10,000 characters.
- **Recipients selection**
  - **Signers Item List** – the item list on the form where each row is one signer. Select the **Name**, **E-mail** and, optionally, **Phone Number** columns.
  - **Additional SMS verification** – select it to make signers confirm their identity with an SMS code before signing. Requires phone numbers on the list.

## Send envelope for embedded signing

Sends the selected attachments for signing by one person, who signs them right away in the browser without waiting for an email – usually the current user. Use it together with the **Signing redirect** action, which opens the signing page. The action saves the signer's details in form fields that the redirect uses later.

- **DocuSign API settings**, **Output parameters**, **Attachment selection** – the same as in [Send envelope](#send-envelope).
- **Recipient selection**
  - **Signer Name**, **Signer Mail** – the details of the person who will sign. You can type them in or take them from the form.
  - **Signer phone number** – needed only for SMS verification.
  - **Additional SMS verification** – select it to make the signer confirm their identity with an SMS code before signing.
- **Embedded signing configuration** – four text form fields (they can be hidden) where the action saves the signer's details: **Field for signer name**, **Field for signer e-mail**, **Field for recipient id** and **Field for client user id**. Select the same form fields in the Signing redirect action.
- **Message subject**
  - **Subject** – the envelope name shown in DocuSign, up to 100 characters.

## Signing redirect

Opens the DocuSign page where the user signs the documents sent by **Send envelope for embedded signing**. Add it on a path, for example "Sign", in the step where the instance waits for the signature. After signing, the user returns to the address you provide, usually the instance form. The signing link works only once, so the action creates a new one every time the path is used.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Url to the form** – the address the user returns to after signing.
- **Relative URL** – select it if you enter only the end of the address. The beginning of the WEBCON portal address is added automatically.
- **Envelope GUID** – the form field with the envelope ID.
- **Embedded user name**, **Embedded user e-mail**, **Embedded user recipient id**, **Embedded user client user id** – the same form fields you selected in Send envelope for embedded signing.

## Send reminder

Sends the envelope again to the people who have not signed it yet – they get another email with a link to sign. Add the action, for example, on a "Remind" path or in an action run after a timeout in the step where the instance waits for the signature.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Envelope ID** – the form field with the envelope ID.

## Check document status

Checks the current status of one envelope and saves it in a form field, for example to show it to the user or to use it in a condition. The status is saved as one of: `sent` (sent), `delivered` (opened by the recipient), `completed` (signed by everyone), `declined` (declined), `voided` (voided). Do not run the action more than once every 15 minutes for the same instance – that is as often as DocuSign allows.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Input parameters**
  - **Envelope ID** – the form field with the envelope ID.
  - **Copy Status to field** – the form field where the action saves the status.

## Check status of all documents

A cyclical action that checks all instances waiting for a signature in the selected step. When an envelope is signed by everyone, it moves the instance along the success path; when the envelope is declined or voided, along the error path. The other instances wait until the next run. Add it to the cyclical actions of the process and run it no more often than every 20 minutes.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Workflow section**
  - **Step ID** – the ID of the step where the instances wait for the signature.
  - **Success path ID** – the path for instances whose documents everyone has signed.
  - **Error path ID** – the path for instances whose envelope was declined or voided.
  - **Envelope ID field name** – the database name of the form field where the envelope ID is saved, for example `WFD_AttText1`. You can find it in the form field properties.
- **Maximum execution time in seconds** – after this time the action stops, and the remaining instances are checked in the next run. The default is 120.
- **Maximum envelope lifetime in days** – the action only considers envelopes whose status changed within this number of days. The default is 30.

## Download documents

Downloads the signed documents from DocuSign and saves them as PDF attachments of the instance. Add the action on a path run after signing is finished, for example the success path of Check status of all documents. The signed files can be added next to the originals or replace them.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Document settings**
  - **Envelope ID** – the form field with the envelope ID.
  - **Sent Document ID** – the form field selected in the action that sent the envelope.
- **Output parameters**
  - **Category** – the attachment category for the signed files. Leave it empty to not set a category.
  - **Suffix** – text added to the file name, `_sign` by default (for example `contract.pdf` → `contract_sign.pdf`). Leave it empty to replace the original attachment with the signed file.

## Void envelope

Cancels the signing: voids the envelope in DocuSign, and the signers are told that the documents no longer need their signature. Use the action, for example, on a "Cancel" path. An envelope that everyone has already signed cannot be voided.

- **DocuSign API settings** – see [Common settings](#common-settings).
- **Envelope ID** – the form field with the envelope ID.
