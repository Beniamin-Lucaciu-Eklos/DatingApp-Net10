import { Component, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { MembersService as MembersService } from '../../_services/members.service';
import { Member } from '../../_models/member';
import { MemberCard } from '../member-card/member-card';

@Component({
  selector: 'app-member-list',
  imports: [MemberCard],
  templateUrl: './member-list.html',
  styleUrl: './member-list.css',
})
export class MemberList implements OnInit {
  memberService = inject(MembersService);

  ngOnInit(): void {
    if(this.memberService.members().length === 0) this.loadMembers();
  }

  loadMembers() {
    this.memberService.getMembers();
  }
}
