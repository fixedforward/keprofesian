# AWS and Terraform: read-only

Never run commands that create, change or delete AWS resources. I apply changes myself
(or via CI) after review.
- No `terraform apply`, `terraform destroy`, `terraform import`, `terraform state rm/mv/push`,
  `terraform taint/untaint`, or `terraform plan` without `-lock=false` (it takes a state lock).
- No AWS CLI/SDK calls that write: e.g. `create-*`, `put-*`, `update-*`, `delete-*`,
  `attach-*`, `detach-*`, `tag-*`, `set-*`, `start-*`, `stop-*`, `run-*`, `publish-*`.
- Read-only is fine: `describe-*`, `get-*`, `list-*`, `sts get-caller-identity`,
  `terraform fmt`, `terraform validate`, `terraform plan -lock=false`.
- Editing `.tf` files and opening PRs is fine; applying them is not.
- If a task needs a change in AWS, stop and tell me the exact command so I can run it.
